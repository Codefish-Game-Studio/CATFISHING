using UnityEngine;

[CreateAssetMenu(fileName = "New Player", menuName = "Code Crusaders/Catfishing/Player")]
public class PlayerData : ScriptableObject
{
    public string Name = "Cat";

    [Header("Visuals")]
    public RuntimeAnimatorController AnimatorController;
    public Sprite BattleSprite;

    [Header("Stats")]
    public int Hp = 150;
    public int Attack = 25;
    public int Heal = 20;
}
