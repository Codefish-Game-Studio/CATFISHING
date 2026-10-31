using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D), typeof(Rigidbody2D))]
public class FishBehaviour : MonoBehaviour
{
    [Header("Fish Data")]
    public FishData Data;

    public enum FishBehaviorType
    {
        Standard,
        Evasive,
        Elusive
    }

    [Header("Behavior Settings")]
    [SerializeField] private FishBehaviorType _behaviorType = FishBehaviorType.Standard;

    [Header("Movement Settings")]
    [SerializeField] private float _normalSpeed = 2f;
    [SerializeField] private Vector2 _xBoundaries;
    [SerializeField] private Vector2 _yBoundaries;

    [Header("Fleeing Settings")]
    [SerializeField] private float _fleeSpeedMultiplier = 2f;
    [SerializeField] private float _fleeDuration = 2f;

    [Header("Eluding Settings")]
    [SerializeField] private Vector2 _eludeInterval = new Vector2(3f, 7f);

    private SpriteRenderer _spriteRenderer;
    private Collider2D _fishCollider;
    private Rigidbody2D _fishRigidbody;
    private float _currentSpeed;
    private Vector2 _currentDirection;
    private bool _isSpawning;
    private bool _isInvulnerable;
    private Coroutine _fadeRoutine;
    private Coroutine _fleeRoutine;
    private Coroutine _elusiveRoutine;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _fishCollider = GetComponent<Collider2D>();
        _fishRigidbody = GetComponent<Rigidbody2D>();

        _fishRigidbody.bodyType = RigidbodyType2D.Kinematic;

        _currentSpeed = _normalSpeed;
    }

    void Start()
    {
        StartCoroutine(Spawning());
    }

    void Update()
    {
        if (_isSpawning)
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
        _isSpawning = true;

        SetInvulnerability(true);
        SetAlpha(0f);

        float startY = transform.position.y;
        float targetY = _yBoundaries.x;

        while (transform.position.y < targetY)
        {
            float spawnProgress = Mathf.InverseLerp(startY, targetY, transform.position.y);
            SetAlpha(Mathf.Lerp(0f, 1f, spawnProgress));

            yield return null;
        }

        SetAlpha(1f);
        _isSpawning = false;
        SetInvulnerability(false);
        SetRandomDirection();

        if (_behaviorType == FishBehaviorType.Elusive)
        {
            _elusiveRoutine = StartCoroutine(Eluding());
        }
    }

    private void Move()
    {
        transform.Translate(_currentDirection * _currentSpeed * Time.deltaTime);
        CheckBoundaries();
    }

    private void CheckBoundaries()
    {
        Vector3 pos = transform.position;
        bool hitBoundary = false;

        if (pos.x <= _xBoundaries.x || pos.x >= _xBoundaries.y)
        {
            _currentDirection.x = -_currentDirection.x;
            pos.x = Mathf.Clamp(pos.x, _xBoundaries.x, _xBoundaries.y);
            hitBoundary = true;
        }

        if (pos.y <= _yBoundaries.x || pos.y >= _yBoundaries.y)
        {
            _currentDirection.y = -_currentDirection.y;
            pos.y = Mathf.Clamp(pos.y, _yBoundaries.x, _yBoundaries.y);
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

        _currentDirection = new Vector2(randomX, randomY).normalized;

        Flip();
    }

    private void Flip()
    {
        if (_currentDirection.x > 0)
        {
            _spriteRenderer.flipX = true;
        }
        else if (_currentDirection.x < 0)
        {
            _spriteRenderer.flipX = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !_isSpawning)
        {
            if (_fleeRoutine != null) StopCoroutine(_fleeRoutine);
            _fleeRoutine = StartCoroutine(Fleeing());
        }
    }

    private IEnumerator Fleeing()
    {
        float multiplier = _behaviorType == FishBehaviorType.Evasive ? _fleeSpeedMultiplier * 1.5f : _fleeSpeedMultiplier;
        float duration = _behaviorType == FishBehaviorType.Evasive ? _fleeDuration * 1.5f : _fleeDuration;

        _currentSpeed = _normalSpeed * multiplier;
        _currentDirection.x = -_currentDirection.x;

        Flip();

        yield return new WaitForSeconds(duration);

        _currentSpeed = _normalSpeed;
    }

    public void SetInvulnerability(bool state)
    {
        _isInvulnerable = state;
        _fishCollider.enabled = !state;

        if (!_isSpawning)
        {
            if (_fadeRoutine != null) StopCoroutine(_fadeRoutine);

            float targetAlpha = state ? 0.25f : 1f;
            _fadeRoutine = StartCoroutine(Fading(targetAlpha, 1f));
        }
    }

    private void SetAlpha(float alpha)
    {
        if (_spriteRenderer != null)
        {
            Color c = _spriteRenderer.color;
            c.a = alpha;
            _spriteRenderer.color = c;
        }
    }

    private IEnumerator Fading(float targetAlpha, float duration)
    {
        float startAlpha = _spriteRenderer.color.a;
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
            yield return new WaitForSeconds(Random.Range(_eludeInterval.x, _eludeInterval.y));

            SetInvulnerability(!_isInvulnerable);
        }
    }

    public void GetCaught()
    {
        GameManager.Instance.SetOponent(Data);
    }
}
