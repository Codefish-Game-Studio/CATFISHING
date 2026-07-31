using UnityEngine;

[CreateAssetMenu(fileName = "New Fish", menuName = "Code Crusaders/Catfishing/Fish")]
public class FishData : ScriptableObject
{
    public int Id;
    public string Name;
    public GameObject MiniPrefab;
    public GameObject BattlePrefab;

    [Header("Stats")]
    public int Hp;
    public int Attack;
}
