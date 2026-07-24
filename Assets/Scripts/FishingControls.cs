using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FishingControls : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [Header("Visuals")]
    public Sprite closedPawSprite;
    public Sprite openPawSprite;

    [Header("Controls")]
    [SerializeField] private Transform center;
    [SerializeField] private float radius;
    [SerializeField] private LayerMask targetLayer;

    [Header("Boundaries")]
    [SerializeField] private Vector2 xBoundaries;
    [SerializeField] private Vector2 yBoundaries;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Move();
        Catch();
        Flip();
    }

    void Move()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        transform.position = new Vector3(Mathf.Clamp(mousePos.x, xBoundaries.x, xBoundaries.y), Mathf.Clamp(mousePos.y, yBoundaries.x, yBoundaries.y), 0);
    }

    void Catch()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            spriteRenderer.sprite = closedPawSprite;

            Collider2D[] hitColliders = Physics2D.OverlapCircleAll(center.position, radius, targetLayer);

            for (int i = 0; i < hitColliders.Length; i++)
            {
                if (hitColliders[0].TryGetComponent<Fish>(out var fish))
                {
                    fish.GetCaught();
                }
            }

            // foreach (var collider in hitColliders)
            // {
            //     if (collider.TryGetComponent<Fish>(out var fish))
            //     {
            //         fish.GetCaught();
            //     }
            // }
        }
        else if (Input.GetButtonUp("Fire1"))
        {
            spriteRenderer.sprite = openPawSprite;
        }
    }

    void Flip()
    {
        spriteRenderer.flipX = transform.position.x < 0;

        Vector3 angles = transform.localEulerAngles;
        angles.z = transform.position.x < 0 ? 10f : -10f;
        transform.localEulerAngles = angles;
    }

    public void OnDrawGizmos()
    {
        if (center == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(center.position, radius);
    }
}
