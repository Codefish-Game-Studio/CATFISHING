using System;
using UnityEngine;

public class BattleCombatant
{
    private string _name;
    private int _maxHp;
    private int _currentHp;
    private int _baseAttack;
    private int _baseHeal;
    private SkillData _specialSkill;
    private Sprite _combatantSprite;

    // Status effect state
    private int _burnTurnsRemaining;
    private int _burnDamagePerTurn;
    private bool _hasAttackBuff;
    private float _attackBuffPercent;
    private bool _hasShield;
    private int _stunTurnsRemaining;

    public event Action<int, int> OnHpChanged;

    public string Name => _name;
    public int MaxHp => _maxHp;
    public int CurrentHp => _currentHp;
    public int BaseAttack => _baseAttack;
    public int BaseHeal => _baseHeal;
    public SkillData SpecialSkill => _specialSkill;
    public Sprite CombatantSprite => _combatantSprite;

    public bool IsBurning => _burnTurnsRemaining > 0;
    public int BurnTurnsRemaining => _burnTurnsRemaining;
    public bool HasAttackBuff => _hasAttackBuff;
    public float AttackBuffPercent => _attackBuffPercent;
    public bool HasShield => _hasShield;
    public bool IsStunned => _stunTurnsRemaining > 0;
    public bool IsDefeated => _currentHp <= 0;

    public BattleCombatant(string name, int maxHp, int baseAttack, int baseHeal, SkillData specialSkill, Sprite sprite = null)
    {
        _name = name;
        _maxHp = Mathf.Max(1, maxHp);
        _currentHp = _maxHp;
        _baseAttack = Mathf.Max(1, baseAttack);
        _baseHeal = Mathf.Max(1, baseHeal);
        _specialSkill = specialSkill;
        _combatantSprite = sprite;
    }

    public void SetSpecialSkill(SkillData skill)
    {
        _specialSkill = skill;
    }

    public int TakeDamage(int rawDamage, out bool wasShielded)
    {
        if (_hasShield)
        {
            _hasShield = false;
            wasShielded = true;
            return 0;
        }

        wasShielded = false;
        int damage = Mathf.Max(1, rawDamage);
        _currentHp = Mathf.Max(0, _currentHp - damage);
        OnHpChanged?.Invoke(_currentHp, _maxHp);
        return damage;
    }

    public int Heal(int amount)
    {
        int actualHeal = Mathf.Clamp(amount, 0, _maxHp - _currentHp);
        _currentHp += actualHeal;
        OnHpChanged?.Invoke(_currentHp, _maxHp);
        return actualHeal;
    }

    public void ApplyBurn(int durationTurns, int damagePerTurn)
    {
        _burnTurnsRemaining = Mathf.Max(_burnTurnsRemaining, durationTurns);
        _burnDamagePerTurn = damagePerTurn;
    }

    public void ApplyAttackBuff(float percent)
    {
        _hasAttackBuff = true;
        _attackBuffPercent = percent;
    }

    public void ApplyShield()
    {
        _hasShield = true;
    }

    public void ApplyStun(int turns)
    {
        _stunTurnsRemaining = Mathf.Max(_stunTurnsRemaining, turns);
    }

    public int CalculateBasicAttackDamage(out bool buffConsumed)
    {
        if (_hasAttackBuff)
        {
            float bonusMultiplier = 1f + (_attackBuffPercent / 100f);
            int damage = Mathf.RoundToInt(_baseAttack * bonusMultiplier);
            _hasAttackBuff = false;
            buffConsumed = true;
            return damage;
        }

        buffConsumed = false;
        return _baseAttack;
    }

    public bool TickBurn(out string burnMessage)
    {
        if (_burnTurnsRemaining > 0)
        {
            int damage = _burnDamagePerTurn;
            _currentHp = Mathf.Max(0, _currentHp - damage);
            _burnTurnsRemaining--;
            OnHpChanged?.Invoke(_currentHp, _maxHp);
            burnMessage = LocalizationManager.Get("battle.log.burn_damage", _name, damage);
            return true;
        }

        burnMessage = string.Empty;
        return false;
    }

    public bool TickStun(out string stunMessage)
    {
        if (_stunTurnsRemaining > 0)
        {
            _stunTurnsRemaining--;
            stunMessage = LocalizationManager.Get("battle.log.stunned", _name);
            return true;
        }

        stunMessage = string.Empty;
        return false;
    }
}
