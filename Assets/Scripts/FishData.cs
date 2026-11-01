using UnityEngine;

[CreateAssetMenu(fileName = "New Fish", menuName = "Code Crusaders/Catfishing/Fish")]
public class FishData : ScriptableObject
{
    public int Id;
    public string Name;

    [Header("Visuals")]
    public GameObject FishingPrefab;
    public RuntimeAnimatorController AnimatorController;
    public Sprite BattleSprite;

    [Header("Stats")]
    public int Hp;
    public int Attack;
    public int Heal;
    public SkillData SpecialSkill;
}
