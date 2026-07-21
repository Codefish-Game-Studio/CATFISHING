using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [SerializeField] Transform paw;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position = new Vector2(Mathf.Clamp(paw.position.x, -4f, 1f), Mathf.Clamp(paw.position.y, 2.8f, 2.8f));

        spriteRenderer.flipX = transform.position.x < 0;
    }
}
