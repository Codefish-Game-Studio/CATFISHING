using System.Collections;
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
    private int xDirection;
    private int yDirection;

    [SerializeField] private float speed;
    [SerializeField] private Vector2 xBoundaries;
    [SerializeField] private Vector2 yBoundaries;
    [SerializeField] private float spawnDelay;

    void Start()
    {
        StartCoroutine(Spawning());
    }

    void Update()
    {
        Move();

        if (transform.position.x <= xBoundaries.x || transform.position.x >= xBoundaries.y)
        {
            Turn(xDirection);
        }

        if (transform.position.y <= yBoundaries.x || transform.position.y >= yBoundaries.y)
        {
            Turn(yDirection);
        }
    }

    IEnumerator Spawning()
    {
        yDirection = 1;

        int randomX = Random.Range(0, 2);
        int randomY = Random.Range(0, 2);

        yield return new WaitForSeconds(spawnDelay);

        xDirection = randomX == 0 ? 1 : -1;
        yDirection = randomY == 0 ? 1 : -1;
    }

    void Move()
    {
        transform.Translate(new Vector2(xDirection, yDirection) * speed * Time.deltaTime);

        transform.position = new Vector2(Mathf.Clamp(transform.position.x, xBoundaries.x, xBoundaries.y), Mathf.Clamp(transform.position.y, yBoundaries.x, yBoundaries.y));
    }

    void Turn(int direction)
    {
        if (direction == xDirection)
        {
            xDirection = -xDirection;
        }
        else if (direction == yDirection)
        {
            yDirection = -yDirection;
        }
    }
}
