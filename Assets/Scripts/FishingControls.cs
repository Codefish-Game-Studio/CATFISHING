using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FishingControls : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    private bool _hasCaught;

    [Header("Visuals")]
    public Sprite ClosedPawSprite;
    public Sprite OpenPawSprite;

    [Header("Controls")]
    [SerializeField] private Transform _center;
    [SerializeField] private float _radius;
    [SerializeField] private LayerMask _targetLayer;

    [Header("Boundaries")]
    [SerializeField] private Vector2 _xBoundaries;
    [SerializeField] private Vector2 _yBoundaries;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        CursorHandler.Show(false);
    }

    void Update()
    {
        if (_hasCaught) return;
        if (SceneLoader.Instance != null && SceneLoader.Instance.IsTransitioning) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PauseScreen.Instance != null)
            {
                PauseScreen.Instance.Toggle();
                return;
            }
        }

        if (Time.timeScale == 0f) return;

        Move();
        Catch();
        Flip();
    }

    void Move()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        transform.position = new Vector3(Mathf.Clamp(mousePos.x, _xBoundaries.x, _xBoundaries.y), Mathf.Clamp(mousePos.y, _yBoundaries.x, _yBoundaries.y), 0);
    }

    void Catch()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            _spriteRenderer.sprite = ClosedPawSprite;

            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(_center.position, _radius, _targetLayer);

            for (int i = 0; i < hitColliders.Length; i++)
            {
                if (hitColliders[i].TryGetComponent<Fish>(out var fish))
                {
                    _hasCaught = true;
                    fish.GetCaught();
                    break;
                }
                else if (hitColliders[i].TryGetComponent<FishBehaviour>(out var fishBehaviour))
                {
                    _hasCaught = true;
                    fishBehaviour.GetCaught();
                    break;
                }
            }
        }
        else if (Input.GetButtonUp("Fire1"))
        {
            _spriteRenderer.sprite = OpenPawSprite;
        }
    }

    void Flip()
    {
        _spriteRenderer.flipX = transform.position.x < 0;

        Vector3 angles = transform.localEulerAngles;
        angles.z = transform.position.x < 0 ? 10f : -10f;
        transform.localEulerAngles = angles;
    }

    public void OnDrawGizmos()
    {
        if (_center == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(_center.position, _radius);
    }
}
