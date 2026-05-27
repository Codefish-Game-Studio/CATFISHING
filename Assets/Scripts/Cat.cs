using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : MonoBehaviour
{
    [SerializeField] Transform paw;

    void Update()
    {
        transform.position = new Vector2(Mathf.Clamp(paw.position.x, -6.41f, 0.96f), Mathf.Clamp(paw.position.y, 3.08f, 3.08f));
    }
}
