using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
//O peixe deve entrar em cena intangível até uma posição vertical aleatória dentro dos limites do aquário
//Ao chegar na posição, o seu comportamendo deve ser ativado e ele deixa de ser intangível
//Os peixes não podem sair dos limites do aquário (x = -7.3f ~ 4.3f / y = -2.6f ~ 0f)
//Os três peixes devem ter comportamentos diferentes e trocam de direção ao encostar na pata do gato
//O Peixe Normal apenas se movimenta para a esquerda e direita
//O Peixe Sol se movimenta mais rápido e em zig e zag na vertical
//O Peixe Lua se movimenta mais devagar, porém troca entre o estado de tangibilidade
public class FishAI : MonoBehaviour
{
    float dirX, dirY;
    float currentSpeed, regularSpeed, alternateSpeed;
    float rPosY;
    bool isSpawning, behaviourReady, ativouComportamento = false;
    int behaviourMode;
    SpriteRenderer spriteRenderer;
    Color color;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        InitiateBehaviour();
    }

    void FixedUpdate()
    {
        if (isSpawning)
            EntrarEmCena(dirY, currentSpeed);
        else
        {
            if (color.a < 1f)
            {
                color.a += 0.5f * Time.deltaTime;
                spriteRenderer.color = color;
            }

            transform.position = new Vector2(Mathf.Clamp(transform.position.x, -7.3f, 4.3f), Mathf.Clamp(transform.position.y, -2.6f, 0f));
        }


        if (behaviourReady)
        {
            switch (behaviourMode)
            {
                case 1:
                    Move(dirX, 0, currentSpeed);
                    break;
                case 2:
                    Move(dirX, dirY, currentSpeed);

                    if (!ativouComportamento)
                    {
                        StartCoroutine(ZigZag());
                        ativouComportamento = true;
                    }
                    break;
                case 3:
                    Move(dirX, 0, currentSpeed);

                    if (!ativouComportamento)
                    {
                        StartCoroutine(DisablingHitbox());
                        ativouComportamento = true;
                    }
                    break;
            }
        }

        if (transform.position.x <= -7.3f || transform.position.x >= 4.3f)
            Flip();
    }

    void InitiateBehaviour()
    {
        isSpawning = true;
        behaviourReady = false;

        switch (gameObject.name)
        {
            case "PeixeNormal(Clone)":
                currentSpeed = 3f;
                behaviourMode = 1;
                break;
            case "PeixeSol(Clone)":
                currentSpeed = 4f;
                behaviourMode = 2;
                break;
            case "PeixeLua(Clone)":
                currentSpeed = 2f;
                behaviourMode = 3;
                break;
        }

        int rNum = Random.Range(0, 2);

        if (rNum == 0)
        {
            dirX = -1f;
            spriteRenderer.flipX = false;
        }
        else
        {
            dirX = 1f;
            spriteRenderer.flipX = true;
        }

        dirY = 1f;
        alternateSpeed = currentSpeed * 2;
        regularSpeed = currentSpeed;
        rPosY = Random.Range(-2.6f, 0f);
        color = spriteRenderer.color;
    }

    void EntrarEmCena(float dirY, float vel)
    {
        GetComponent<CircleCollider2D>().enabled = false;
        transform.Translate(new Vector2(transform.position.x, dirY) * vel * Time.deltaTime);

        if (transform.position.y >= rPosY)
        {
            isSpawning = false;
            behaviourReady = true;
            GetComponent<CircleCollider2D>().enabled = true;
        }
    }

    void Move(float dirX, float dirY, float speed)
    {
        transform.Translate(new Vector2(dirX, dirY) * speed * Time.deltaTime);
    }

    void Flip()
    {
        dirX *= -1;
        spriteRenderer.flipX = !spriteRenderer.flipX;
    }

    IEnumerator Fleeing()
    {
        Flip();
        currentSpeed = alternateSpeed;
        yield return new WaitForSeconds(2f);
        currentSpeed = regularSpeed;
    }

    IEnumerator ZigZag()
    {
        while (true)
        {
            dirY *= -1;
            yield return new WaitForSeconds(0.3f);
        }
    }

    IEnumerator DisablingHitbox()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 3f));
            GetComponent<CircleCollider2D>().enabled = false;

            while (color.a > 0.1f)
            {
                color.a -= 1f * Time.deltaTime;
                spriteRenderer.color = color;
                yield return null;
            }

            yield return new WaitForSeconds(Random.Range(1f, 6f));
            GetComponent<CircleCollider2D>().enabled = true;

            while (color.a < 1f)
            {
                color.a += 1f * Time.deltaTime;
                spriteRenderer.color = color;
                yield return null;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            int rNum = Random.Range(0, 2);

            if (rNum == 1)
                StartCoroutine(Fleeing());
        }
    }
}
