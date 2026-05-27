using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishingControls : MonoBehaviour
{
    private Rigidbody2D playerRigidbody;
    public Sprite closedPawSprite, openPawSprite;
    private Collider2D targetCollider;
    private float dirX, dirY;
    private bool hasFoundTarget = false;

    void Start()
    {
        playerRigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Move();
        Catch();
    }

    void Move()
    {
        dirX = Input.GetAxis("Mouse X");
        dirY = Input.GetAxis("Mouse Y");
        playerRigidbody.velocity = new Vector2(dirX, dirY) * 500f * Time.deltaTime;

        transform.position = new Vector2(Mathf.Clamp(transform.position.x, -7.24f, 4.02f), Mathf.Clamp(transform.position.y, -1.03f, 1.07f));
    }

    void Catch()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            GetComponent<SpriteRenderer>().sprite = closedPawSprite;

            if (hasFoundTarget && targetCollider != null)
            {
                Destroy(targetCollider.gameObject);
            }
        }
        else if (Input.GetButtonUp("Fire1"))
        {
            GetComponent<SpriteRenderer>().sprite = openPawSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Target"))
        {
            targetCollider = col;
            hasFoundTarget = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Target"))
            hasFoundTarget = false;
    }
}
