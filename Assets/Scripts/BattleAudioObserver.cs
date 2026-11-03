using System;
using UnityEngine;

[DefaultExecutionOrder(-10)]
public class BattleAudioObserver : MonoBehaviour
{
    void OnEnable()
    {
        BattleManager.OnPlayerAttacked += HandlePlayerAttacked;
        BattleManager.OnEnemyAttacked += HandleEnemyAttacked;
        BattleManager.OnCombatantHealed += HandleCombatantHealed;
        BattleManager.OnSpecialSkillUsed += HandleSpecialSkillUsed;
        BattleManager.OnCatVictoryCelebration += HandleCatVictoryCelebration;
    }

    void OnDisable()
    {
        BattleManager.OnPlayerAttacked -= HandlePlayerAttacked;
        BattleManager.OnEnemyAttacked -= HandleEnemyAttacked;
        BattleManager.OnCombatantHealed -= HandleCombatantHealed;
        BattleManager.OnSpecialSkillUsed -= HandleSpecialSkillUsed;
        BattleManager.OnCatVictoryCelebration -= HandleCatVictoryCelebration;
    }

    private void HandlePlayerAttacked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SoundEffect.CatAttackSFX);
        }
    }

    private void HandleEnemyAttacked()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SoundEffect.FishAttackSFX);
        }
    }

    private void HandleCombatantHealed()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(SoundEffect.HealSFX);
        }
    }

    private void HandleSpecialSkillUsed(SkillData skill)
    {
        if (skill == null || AudioManager.Instance == null) return;

        switch (skill.EffectType)
        {
            case SpecialEffectType.Burn:
                AudioManager.Instance.PlaySFX(SoundEffect.BurnSFX);
                break;

            case SpecialEffectType.AttackBuff:
                AudioManager.Instance.PlaySFX(SoundEffect.BuffSFX);
                break;

            case SpecialEffectType.Shield:
                AudioManager.Instance.PlaySFX(SoundEffect.FreezeSFX);
                break;

            default:
                string skillName = skill.SkillName ?? string.Empty;
                string assetName = skill.name ?? string.Empty;
                if (skillName.IndexOf("Burn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    skillName.IndexOf("Solar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    skillName.IndexOf("Queimadura", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    assetName.IndexOf("Burn", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    AudioManager.Instance.PlaySFX(SoundEffect.BurnSFX);
                }
                else if (skillName.IndexOf("Pump", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         skillName.IndexOf("Buff", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         skillName.IndexOf("Bombear", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         assetName.IndexOf("Buff", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    AudioManager.Instance.PlaySFX(SoundEffect.BuffSFX);
                }
                else if (skillName.IndexOf("Shield", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         skillName.IndexOf("Lunar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         skillName.IndexOf("Escudo", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         skillName.IndexOf("Freeze", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         assetName.IndexOf("Shield", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    AudioManager.Instance.PlaySFX(SoundEffect.FreezeSFX);
                }
                break;
        }
    }

    private void HandleCatVictoryCelebration()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.DuckMusic(0.25f, 2.0f);
            AudioManager.Instance.PlaySFX(SoundEffect.CatVictorySFX);
        }
    }
}
