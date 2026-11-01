using UnityEngine;

public enum SkillType
{
    Attack,
    Heal,
    Special
}

public enum SpecialEffectType
{
    None,
    Burn,        // Sunfish: Opponent burns for X turns, losing X HP each turn
    AttackBuff,  // Pumped Fish: User's next basic attack damage is increased by X%
    Shield,      // Moonfish Option 1: Negates incoming damage from the next attack
    Stun,        // Moonfish Option 2: Opponent skips their next turn
    Lifesteal    // Moonfish Option 3: Deals damage and recovers HP
}

[CreateAssetMenu(fileName = "New Skill", menuName = "Code Crusaders/Catfishing/Skill")]
public class SkillData : ScriptableObject
{
    [Header("Skill Information")]
    [SerializeField] private string _skillName;
    [TextArea(2, 4)]
    [SerializeField] private string _description;
    [SerializeField] private SkillType _type = SkillType.Special;

    [Header("Base Values")]
    [Tooltip("Base damage dealt for attacks, or base HP restored for heal.")]
    [SerializeField] private int _baseValue = 10;

    [Header("Special Effect")]
    [SerializeField] private SpecialEffectType _effectType = SpecialEffectType.None;

    [Header("Burn Effect Settings (Sunfish)")]
    [Tooltip("Number of turns the burn effect lasts on the opponent.")]
    [SerializeField] private int _burnTurns = 3;
    [Tooltip("Damage dealt to the opponent at the start of each turn while burning.")]
    [SerializeField] private int _burnDamagePerTurn = 5;

    [Header("Attack Buff Effect Settings (Pumped Fish)")]
    [Tooltip("Percentage increase applied only to the next basic attack (e.g. 50 = +50% damage).")]
    [SerializeField] private float _attackBuffPercent = 50f;

    [Header("Moonfish Effect Settings")]
    [Tooltip("For Shield: Blocks next attack. For Stun: Number of turns target skips.")]
    [SerializeField] private int _effectDurationTurns = 1;
    [Tooltip("For Lifesteal: Percentage of damage dealt restored to user HP.")]
    [SerializeField] private float _lifestealPercent = 100f;

    public string SkillName => _skillName;
    public string Description => _description;
    public SkillType Type => _type;
    public int BaseValue => _baseValue;
    public SpecialEffectType EffectType => _effectType;

    public int BurnTurns => _burnTurns;
    public int BurnDamagePerTurn => _burnDamagePerTurn;
    public float AttackBuffPercent => _attackBuffPercent;
    public int EffectDurationTurns => _effectDurationTurns;
    public float LifestealPercent => _lifestealPercent;
}
