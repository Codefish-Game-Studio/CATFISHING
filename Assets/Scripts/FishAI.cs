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
    private float dirX, dirY;
}
