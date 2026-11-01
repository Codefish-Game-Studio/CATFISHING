using UnityEngine;

public enum EnemyAIState
{
    Aggressive,
    Tactical,
    Defensive
}

public class EnemyBattleAI
{
    private EnemyAIState _currentState = EnemyAIState.Tactical;

    public EnemyAIState CurrentState => _currentState;

    public SkillType DecideAction(BattleCombatant enemy, BattleCombatant player)
    {
        _currentState = EvaluateState(enemy, player);

        float attackWeight = 35f;
        float healWeight = 30f;
        float specialWeight = 35f;

        // If at full HP, do not prioritize heal
        if (enemy.CurrentHp >= enemy.MaxHp)
        {
            healWeight = 0f;
        }

        // If no special skill is available, eliminate special weight
        if (enemy.SpecialSkill == null)
        {
            specialWeight = 0f;
        }

        switch (_currentState)
        {
            case EnemyAIState.Defensive:
                healWeight = (enemy.CurrentHp < enemy.MaxHp) ? 60f : 0f;
                attackWeight = 25f;
                specialWeight = (enemy.SpecialSkill != null) ? 15f : 0f;
                break;

            case EnemyAIState.Aggressive:
                attackWeight = 70f;
                specialWeight = (enemy.SpecialSkill != null) ? 15f : 0f;
                healWeight = (enemy.CurrentHp < enemy.MaxHp) ? 15f : 0f;
                break;

            case EnemyAIState.Tactical:
                specialWeight = (enemy.SpecialSkill != null) ? 60f : 0f;
                attackWeight = 30f;
                healWeight = (enemy.CurrentHp < enemy.MaxHp) ? 10f : 0f;
                break;
        }

        float totalWeight = attackWeight + healWeight + specialWeight;
        if (totalWeight <= 0f)
        {
            return SkillType.Attack;
        }

        float roll = Random.Range(0f, totalWeight);

        if (roll < attackWeight)
        {
            return SkillType.Attack;
        }
        else if (roll < attackWeight + healWeight)
        {
            return SkillType.Heal;
        }
        else
        {
            return SkillType.Special;
        }
    }

    private EnemyAIState EvaluateState(BattleCombatant enemy, BattleCombatant player)
    {
        // Low health triggers defensive behavior
        float hpRatio = (float)enemy.CurrentHp / enemy.MaxHp;
        if (hpRatio <= 0.35f)
        {
            return EnemyAIState.Defensive;
        }

        // If enemy has AttackBuff active, go aggressive to unleash the hit
        if (enemy.HasAttackBuff)
        {
            return EnemyAIState.Aggressive;
        }

        // If enemy has a special skill available to set up
        if (enemy.SpecialSkill != null)
        {
            switch (enemy.SpecialSkill.EffectType)
            {
                case SpecialEffectType.AttackBuff:
                    // If buff is not yet active, tactical state to activate it
                    if (!enemy.HasAttackBuff)
                    {
                        return EnemyAIState.Tactical;
                    }
                    break;

                case SpecialEffectType.Burn:
                    // If target is not currently burning, tactical state to apply burn
                    if (!player.IsBurning)
                    {
                        return EnemyAIState.Tactical;
                    }
                    break;

                case SpecialEffectType.Shield:
                    // If not shielded, tactical state to raise shield
                    if (!enemy.HasShield)
                    {
                        return EnemyAIState.Tactical;
                    }
                    break;

                case SpecialEffectType.Stun:
                    if (!player.IsStunned)
                    {
                        return EnemyAIState.Tactical;
                    }
                    break;

                case SpecialEffectType.Lifesteal:
                    if (enemy.CurrentHp < enemy.MaxHp * 0.75f)
                    {
                        return EnemyAIState.Tactical;
                    }
                    break;
            }
        }

        // Standard default to aggressive
        return EnemyAIState.Aggressive;
    }
}
