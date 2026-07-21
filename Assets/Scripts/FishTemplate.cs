using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Fish", menuName = "CodeCrusaders/Catfishing/Fish")]
public class FishTemplate : ScriptableObject
{
    public int Id;
    public string Name;
    public GameObject MiniPrefab;
    public GameObject BattlePrefab;

    [Header("Stats")]
    public int Hp;
    public int Attack;
}
