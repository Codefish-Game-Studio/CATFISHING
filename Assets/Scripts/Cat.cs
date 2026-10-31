using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    [SerializeField] private Transform _paw;

    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        transform.position = new Vector2(Mathf.Clamp(_paw.position.x, -4f, 1f), Mathf.Clamp(_paw.position.y, 2.8f, 2.8f));

        _spriteRenderer.flipX = transform.position.x < 0;
    }
}
