using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D), typeof(Rigidbody2D))]
public class FishBehaviour : MonoBehaviour
{
    [Header("Fish Data")]
    public FishData data;

    public enum FishBehaviorType
    {
        Standard,
        Evasive,
        Elusive
    }

    [Header("Behavior Settings")]
    [SerializeField] private FishBehaviorType behaviorType = FishBehaviorType.Standard;

    [Header("Movement Settings")]
    [SerializeField] private float normalSpeed = 2f;
    [SerializeField] private Vector2 xBoundaries;
    [SerializeField] private Vector2 yBoundaries;

    [Header("Fleeing Settings")]
    [SerializeField] private float fleeSpeedMultiplier = 2f;
    [SerializeField] private float fleeDuration = 2f;

    [Header("Eluding Settings")]
    [SerializeField] private Vector2 eludeInterval = new Vector2(3f, 7f);

    private SpriteRenderer spriteRenderer;
    private Collider2D fishCollider;
    private Rigidbody2D fishRigidbody;
    private float currentSpeed;
    private Vector2 currentDirection;
    private bool isSpawning;
    private bool isInvulnerable;
    private Coroutine fadeRoutine;
    private Coroutine fleeRoutine;
    private Coroutine elusiveRoutine;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        fishCollider = GetComponent<Collider2D>();
        fishRigidbody = GetComponent<Rigidbody2D>();

        fishRigidbody.bodyType = RigidbodyType2D.Kinematic;

        currentSpeed = normalSpeed;
    }

    void Start()
    {
        StartCoroutine(Spawning());
    }

    void Update()
    {
        if (isSpawning)
        {
            transform.Translate(Vector2.up * 1 * Time.deltaTime);
        }
        else
        {
            Move();
        }
    }

    private IEnumerator Spawning()
    {
        isSpawning = true;

        SetInvulnerability(true);
        SetAlpha(0f);

        float startY = transform.position.y;
        float targetY = yBoundaries.x;

        while (transform.position.y < targetY)
        {
            float spawnProgress = Mathf.InverseLerp(startY, targetY, transform.position.y);
            SetAlpha(Mathf.Lerp(0f, 1f, spawnProgress));

            yield return null;
        }

        SetAlpha(1f);
        isSpawning = false;
        SetInvulnerability(false);
        SetRandomDirection();

        if (behaviorType == FishBehaviorType.Elusive)
        {
            elusiveRoutine = StartCoroutine(Eluding());
        }
    }

    private void Move()
    {
        transform.Translate(currentDirection * currentSpeed * Time.deltaTime);
        CheckBoundaries();
    }

    private void CheckBoundaries()
    {
        Vector3 pos = transform.position;
        bool hitBoundary = false;

        if (pos.x <= xBoundaries.x || pos.x >= xBoundaries.y)
        {
            currentDirection.x = -currentDirection.x;
            pos.x = Mathf.Clamp(pos.x, xBoundaries.x, xBoundaries.y);
            hitBoundary = true;
        }

        if (pos.y <= yBoundaries.x || pos.y >= yBoundaries.y)
        {
            currentDirection.y = -currentDirection.y;
            pos.y = Mathf.Clamp(pos.y, yBoundaries.x, yBoundaries.y);
            hitBoundary = true;
        }

        if (hitBoundary)
        {
            transform.position = pos;
            Flip();
        }
    }

    private void SetRandomDirection()
    {
        float randomX = Random.Range(0.2f, 1f) * (Random.value > 0.5f ? 1f : -1f);
        float randomY = Random.Range(-1f, 1f);

        currentDirection = new Vector2(randomX, randomY).normalized;

        Flip();
    }

    private void Flip()
    {
        if (currentDirection.x > 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (currentDirection.x < 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isSpawning)
        {
            if (fleeRoutine != null) StopCoroutine(fleeRoutine);
            fleeRoutine = StartCoroutine(Fleeing());
        }
    }

    private IEnumerator Fleeing()
    {
        float multiplier = behaviorType == FishBehaviorType.Evasive ? fleeSpeedMultiplier * 1.5f : fleeSpeedMultiplier;
        float duration = behaviorType == FishBehaviorType.Evasive ? fleeDuration * 1.5f : fleeDuration;

        currentSpeed = normalSpeed * multiplier;
        currentDirection.x = -currentDirection.x;

        Flip();

        yield return new WaitForSeconds(duration);

        currentSpeed = normalSpeed;
    }

    public void SetInvulnerability(bool state)
    {
        isInvulnerable = state;
        fishCollider.enabled = !state;

        if (!isSpawning)
        {
            if (fadeRoutine != null) StopCoroutine(fadeRoutine);

            float targetAlpha = state ? 0.25f : 1f;
            fadeRoutine = StartCoroutine(Fading(targetAlpha, 1f));
        }
    }

    private void SetAlpha(float alpha)
    {
        if (spriteRenderer != null)
        {
            Color c = spriteRenderer.color;
            c.a = alpha;
            spriteRenderer.color = c;
        }
    }

    private IEnumerator Fading(float targetAlpha, float duration)
    {
        float startAlpha = spriteRenderer.color.a;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration));
            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private IEnumerator Eluding()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(eludeInterval.x, eludeInterval.y));

            SetInvulnerability(!isInvulnerable);
        }
    }

    public void GetCaught()
    {
        GameManager.Instance.SetOponent(data);
    }
}