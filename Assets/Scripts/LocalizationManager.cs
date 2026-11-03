using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

/// <summary>
/// Central manager for the game localization system using Unity Localization.
/// Provides fallback dictionaries and helper methods for entity and UI localization.
/// </summary>
public class LocalizationManager : MonoBehaviour
{
    public const string TableName = "GameStrings";
    public const string PrefsKeyLanguage = "Catfishing_Language";

    public const string LocaleEnglish = "en";
    public const string LocalePortuguese = "pt-BR";

    private static LocalizationManager _instance;
    public static LocalizationManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<LocalizationManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("LocalizationManager");
                    _instance = go.AddComponent<LocalizationManager>();
                    DontDestroyOnLoad(go);
                }
            }
            return _instance;
        }
    }

    public static event Action OnLanguageChanged;

    private static readonly Dictionary<string, (string en, string pt)> StringEntries = new Dictionary<string, (string en, string pt)>
    {
        // UI - Main Menu
        { "ui.menu.play", ("Play", "Jogar") },
        { "ui.menu.credits", ("Credits", "Créditos") },
        { "ui.menu.options", ("Options", "Opções") },
        { "ui.menu.quit", ("Quit", "Sair") },
        { "ui.credits.title", ("Credits", "Créditos") },
        { "ui.credits.content", ("- Programming -\nÍcaro \"Adrielic\" Pires\nVictor Cordeiro\n\n- Art -\nBeatriz \"Darukee\" Nascimento\nBruno Barros\n\n- Music & SFX -\nJoão Pedro Borges",
                                 "- Programação -\nÍcaro \"Adrielic\" Pires\nVictor Cordeiro\n\n- Arte -\nBeatriz \"Darukee\" Nascimento\nBruno Barros\n\n- Música e Efeitos -\nJoão Pedro Borges") },
        { "ui.credits.close", ("Close", "Fechar") },

        // UI - Pause Menu
        { "ui.pause.title", ("Pause", "Pausa") },
        { "ui.pause.continue", ("Continue", "Continuar") },
        { "ui.pause.options", ("Options", "Opções") },
        { "ui.pause.menu", ("Menu", "Menu") },

        // UI - Options
        { "ui.options.title", ("OPTIONS", "OPÇÕES") },
        { "ui.options.master_volume", ("Master Volume", "Volume Geral") },
        { "ui.options.music_volume", ("Music Volume", "Volume da Música") },
        { "ui.options.sfx_volume", ("SFX Volume", "Volume dos Efeitos") },
        { "ui.options.close", ("CLOSE", "FECHAR") },
        { "ui.options.language", ("Language", "Idioma") },
        { "ui.options.language_name", ("English", "Português") },

        // UI - Battle Canvas
        { "ui.battle.attack", ("Attack", "Atacar") },
        { "ui.battle.heal", ("Heal", "Curar") },
        { "ui.battle.special", ("Special", "Especial") },
        { "ui.battle.what_to_do", ("What to do?", "O que fazer?") },
        { "ui.prompt.yes", ("Yes", "Sim") },
        { "ui.prompt.no", ("No", "Não") },

        // Battle Logs & Prompts
        { "battle.prompt.learn_skill", ("Do you want to learn {0} from {1}?", "Deseja aprender {0} de {1}?") },
        { "battle.log.wild_appeared", ("A wild {0} appeared!", "Um {0} selvagem apareceu!") },
        { "battle.log.what_will_do", ("What will {0} do?", "O que {0} fará?") },
        { "battle.log.player_buff_empowered", ("{0}'s attack was empowered by buff!", "O ataque de {0} foi fortalecido pelo bônus!") },
        { "battle.log.enemy_buff_empowered", ("{0}'s attack was empowered by buff!", "O ataque de {0} foi fortalecido pelo bônus!") },
        { "battle.log.shield_absorbed", ("{0}'s shield absorbed the attack!", "O escudo de {0} absorveu o ataque!") },
        { "battle.log.player_scratched", ("{0} scratched {1}! Dealt {2} damage!", "{0} arranhou {1}! Causou {2} de dano!") },
        { "battle.log.player_groomed", ("{0} groomed itself to heal! Restored {1} HP!", "{0} se lambeu para se curar! Recuperou {1} PV!") },
        { "battle.log.enemy_attacked", ("{0} attacked! Dealt {1} damage to {2}!", "{0} atacou! Causou {1} de dano a {2}!") },
        { "battle.log.enemy_healed", ("{0} used Heal! Restored {1} HP!", "{0} usou Curar! Recuperou {1} PV!") },
        { "battle.log.special_burn", ("{0} used {1}! {2} is burning for {3} turns!", "{0} usou {1}! {2} está queimando por {3} turnos!") },
        { "battle.log.special_buff", ("{0} used {1}! Next basic attack damage increased by {2}%!", "{0} usou {1}! Próximo ataque básico aumentado em {2}%!") },
        { "battle.log.special_shield", ("{0} used {1}! Raised a protective shield blocking the next attack!", "{0} usou {1}! Ergueu um escudo protetor bloqueando o próximo ataque!") },
        { "battle.log.special_stun", ("{0} used {1}! {2} fell asleep and skips next turn!", "{0} usou {1}! {2} adormeceu e perde o próximo turno!") },
        { "battle.log.shield_blocked_drain", ("{0}'s shield blocked the drain!", "O escudo de {0} bloqueou o dreno!") },
        { "battle.log.special_drain", ("{0} used {1}! Dealt {2} damage and drained {3} HP!", "{0} usou {1}! Causou {2} de dano e drenou {3} PV!") },
        { "battle.log.special_generic", ("{0} used {1}!", "{0} usou {1}!") },
        { "battle.log.player_defeated", ("{0} was defeated...", "{0} foi derrotado...") },
        { "battle.log.enemy_defeated", ("{0} was defeated!", "{0} foi derrotado!") },
        { "battle.log.learned_skill", ("{0} learned {1}!", "{0} aprendeu {1}!") },
        { "battle.log.not_learned_skill", ("{0} decided not to learn the special.", "{0} decidiu não aprender o especial.") },
        { "battle.log.all_fishes_defeated", ("All aquarium fishes defeated! Transitioning to ending...", "Todos os peixes do aquário foram derrotados! Indo para o final...") },
        { "battle.log.burn_damage", ("{0} is hurt by the burn! Lost {1} HP!", "{0} sofreu com a queimadura! Perdeu {1} PV!") },
        { "battle.log.stunned", ("{0} is immobilized and cannot act this turn!", "{0} está imóvel e não pode agir neste turno!") },

        // Entities
        { "entity.player.cat", ("Cat", "Gato") },
        { "entity.fish.wild_fish", ("Wild Fish", "Peixe Selvagem") },
        { "entity.fish.sunfish", ("Sunfish", "Peixe-Sol") },
        { "entity.fish.pumpedfish", ("Pumped Fish", "Peixe Bombado") },
        { "entity.fish.moonfish", ("Moonfish", "Peixe-Lua") },

        // Skills
        { "skill.solar_burn.name", ("Solar Burn", "Queimadura Solar") },
        { "skill.solar_burn.desc", ("Ignites the opponent in solar flames, burning them for X turns and dealing X damage each turn.",
                                    "Incendeia o oponente em chamas solares, queimando-o por X turnos e causando X de dano a cada turno.") },
        { "skill.pump_up.name", ("Pump Up", "Bombear") },
        { "skill.pump_up.desc", ("Flexes muscles powerfully, boosting the damage of the next basic attack by X%.",
                                 "Flexiona os músculos com força, aumentando o dano do próximo ataque básico em X%.") },
        { "skill.lunar_shield.name", ("Lunar Shield", "Escudo Lunar") },
        { "skill.lunar_shield.desc", ("Summons a barrier of soothing moonlight that completely negates the next incoming attack.",
                                      "Invoca uma barreira de luar suave que anula completamente o próximo ataque recebido.")}
    };

    private static string _currentLanguage = LocaleEnglish;
    public static string CurrentLanguage => _currentLanguage;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        _ = Instance;
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeLanguage();
    }

    void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void HandleSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        BindAllSceneTexts();
    }

    private void InitializeLanguage()
    {
        string defaultLanguage = Application.systemLanguage == SystemLanguage.Portuguese ? LocalePortuguese : LocaleEnglish;
        _currentLanguage = PlayerPrefs.GetString(PrefsKeyLanguage, defaultLanguage);

        ApplyLocaleToUnityLocalization(_currentLanguage);
        BindAllSceneTexts();
    }

    public static void SetLanguage(string localeCode)
    {
        if (string.IsNullOrEmpty(localeCode)) return;

        _currentLanguage = localeCode;
        PlayerPrefs.SetString(PrefsKeyLanguage, _currentLanguage);
        PlayerPrefs.Save();

        ApplyLocaleToUnityLocalization(_currentLanguage);
        BindAllSceneTexts();
        OnLanguageChanged?.Invoke();
    }

    public static void CycleLanguage()
    {
        bool isPt = !string.IsNullOrEmpty(_currentLanguage) &&
                    (_currentLanguage.Equals(LocalePortuguese, StringComparison.OrdinalIgnoreCase) ||
                     _currentLanguage.StartsWith("pt", StringComparison.OrdinalIgnoreCase));
        string nextLanguage = isPt ? LocaleEnglish : LocalePortuguese;
        SetLanguage(nextLanguage);
    }

    public static void BindAllSceneTexts()
    {
        TMPro.TextMeshProUGUI[] allTexts = Resources.FindObjectsOfTypeAll<TMPro.TextMeshProUGUI>();
        for (int i = 0; i < allTexts.Length; i++)
        {
            TMPro.TextMeshProUGUI tmp = allTexts[i];
            if (tmp == null || !tmp.gameObject.scene.isLoaded) continue;
            BindText(tmp);
        }
    }

    public static void BindText(TMPro.TextMeshProUGUI tmp)
    {
        if (tmp == null) return;

        LocalizedTMP localized = tmp.GetComponent<LocalizedTMP>();
        if (localized != null)
        {
            localized.UpdateText();
            return;
        }

        string rawText = tmp.text != null ? tmp.text.Trim() : string.Empty;
        string goName = tmp.gameObject.name;
        string parentName = tmp.transform.parent != null ? tmp.transform.parent.gameObject.name : string.Empty;

        string key = null;

        if (rawText.Equals("Play", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Jogar", StringComparison.OrdinalIgnoreCase))
            key = "ui.menu.play";
        else if (rawText.Equals("Credits", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Créditos", StringComparison.OrdinalIgnoreCase))
        {
            if (goName.IndexOf("Button", StringComparison.OrdinalIgnoreCase) >= 0 || parentName.IndexOf("Button", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "ui.menu.credits";
            else
                key = "ui.credits.title";
        }
        else if (rawText.IndexOf("Programming", StringComparison.OrdinalIgnoreCase) >= 0 || rawText.IndexOf("Programação", StringComparison.OrdinalIgnoreCase) >= 0)
            key = "ui.credits.content";
        else if (rawText.Equals("Close", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Fechar", StringComparison.OrdinalIgnoreCase))
            key = "ui.credits.close";
        else if (rawText.Equals("Pause", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Pausa", StringComparison.OrdinalIgnoreCase))
            key = "ui.pause.title";
        else if (rawText.Equals("Continue", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Continuar", StringComparison.OrdinalIgnoreCase))
            key = "ui.pause.continue";
        else if (rawText.Equals("Menu", StringComparison.OrdinalIgnoreCase))
            key = "ui.pause.menu";
        else if (rawText.Equals("OPTIONS", StringComparison.OrdinalIgnoreCase) || rawText.Equals("OPÇÕES", StringComparison.OrdinalIgnoreCase))
            key = "ui.options.title";
        else if (rawText.Equals("Options", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Opções", StringComparison.OrdinalIgnoreCase))
            key = "ui.menu.options";
        else if (rawText.Equals("Quit", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Sair", StringComparison.OrdinalIgnoreCase))
            key = "ui.menu.quit";
        else if (rawText.Equals("Master Volume", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Volume Geral", StringComparison.OrdinalIgnoreCase))
            key = "ui.options.master_volume";
        else if (rawText.Equals("Music Volume", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Volume da Música", StringComparison.OrdinalIgnoreCase))
            key = "ui.options.music_volume";
        else if (rawText.Equals("SFX Volume", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Volume dos Efeitos", StringComparison.OrdinalIgnoreCase))
            key = "ui.options.sfx_volume";
        else if (rawText.Equals("CLOSE", StringComparison.OrdinalIgnoreCase) || rawText.Equals("FECHAR", StringComparison.OrdinalIgnoreCase))
            key = "ui.options.close";
        else if (rawText.Equals("Attack", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Atacar", StringComparison.OrdinalIgnoreCase))
            key = "ui.battle.attack";
        else if (rawText.Equals("Heal", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Curar", StringComparison.OrdinalIgnoreCase))
            key = "ui.battle.heal";
        else if (rawText.Equals("Special", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Especial", StringComparison.OrdinalIgnoreCase))
            key = "ui.battle.special";
        else if (rawText.Equals("Yes", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Sim", StringComparison.OrdinalIgnoreCase))
            key = "ui.prompt.yes";
        else if (rawText.Equals("No", StringComparison.OrdinalIgnoreCase) || rawText.Equals("Não", StringComparison.OrdinalIgnoreCase))
            key = "ui.prompt.no";
        else if (rawText.Equals("What to do?", StringComparison.OrdinalIgnoreCase) || rawText.Equals("O que fazer?", StringComparison.OrdinalIgnoreCase))
            key = "ui.battle.what_to_do";

        if (!string.IsNullOrEmpty(key))
        {
            localized = tmp.gameObject.AddComponent<LocalizedTMP>();
            localized.SetKey(key);
        }
    }

    private static void ApplyLocaleToUnityLocalization(string localeCode)
    {
        try
        {
            if (LocalizationSettings.HasSettings && LocalizationSettings.AvailableLocales != null)
            {
                Locale locale = LocalizationSettings.AvailableLocales.GetLocale(localeCode);
                if (locale != null)
                {
                    LocalizationSettings.SelectedLocale = locale;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[LocalizationManager] Failed to set Unity Localization SelectedLocale: {ex.Message}");
        }
    }

    /// <summary>
    /// Gets a localized string by key with optional formatting arguments.
    /// Prioritizes Unity Localization's StringDatabase if available, otherwise falls back to internal dictionary.
    /// </summary>
    public static string Get(string key, params object[] args)
    {
        if (string.IsNullOrEmpty(key)) return string.Empty;

        // Try Unity Localization StringDatabase first
        try
        {
            if (LocalizationSettings.HasSettings && LocalizationSettings.StringDatabase != null && LocalizationSettings.AvailableLocales != null)
            {
                Locale currentLocale = LocalizationSettings.AvailableLocales.GetLocale(_currentLanguage);
                if (currentLocale != null)
                {
                    string localized = LocalizationSettings.StringDatabase.GetLocalizedString(TableName, key, currentLocale, UnityEngine.Localization.Settings.FallbackBehavior.UseFallback, args);
                    if (!string.IsNullOrEmpty(localized) && !localized.StartsWith("No translation found") && !localized.StartsWith("Missing key"))
                    {
                        return localized;
                    }
                }
            }
        }
        catch
        {
            // Fall back to built-in dictionary
        }

        // Fallback Dictionary Lookup
        if (StringEntries.TryGetValue(key, out var pair))
        {
            bool isPt = !string.IsNullOrEmpty(_currentLanguage) &&
                        (_currentLanguage.Equals(LocalePortuguese, StringComparison.OrdinalIgnoreCase) ||
                         _currentLanguage.StartsWith("pt", StringComparison.OrdinalIgnoreCase));
            string template = isPt ? pair.pt : pair.en;
            if (args != null && args.Length > 0)
            {
                try
                {
                    return string.Format(template, args);
                }
                catch
                {
                    return template;
                }
            }
            return template;
        }

        // Return key if not found
        return key;
    }

    public static string GetPlayerName(PlayerData player)
    {
        if (player == null || string.IsNullOrEmpty(player.Name) || player.Name.Equals("Cat", StringComparison.OrdinalIgnoreCase))
        {
            return Get("entity.player.cat");
        }

        return player.Name;
    }

    public static string GetFishName(FishData fish)
    {
        if (fish == null) return Get("entity.fish.wild_fish");
        return GetFishName(fish.Name);
    }

    public static string GetFishName(string fishName)
    {
        if (string.IsNullOrEmpty(fishName)) return Get("entity.fish.wild_fish");

        if (fishName.IndexOf("Sun", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("entity.fish.sunfish");
        }
        if (fishName.IndexOf("Pump", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("entity.fish.pumpedfish");
        }
        if (fishName.IndexOf("Moon", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("entity.fish.moonfish");
        }

        return fishName;
    }

    public static string GetSkillName(SkillData skill)
    {
        if (skill == null) return Get("ui.battle.special");
        return GetSkillName(skill.SkillName);
    }

    public static string GetSkillName(string skillName)
    {
        if (string.IsNullOrEmpty(skillName)) return Get("ui.battle.special");

        if (skillName.IndexOf("Solar", StringComparison.OrdinalIgnoreCase) >= 0 ||
            skillName.IndexOf("Burn", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("skill.solar_burn.name");
        }
        if (skillName.IndexOf("Pump", StringComparison.OrdinalIgnoreCase) >= 0 ||
            skillName.IndexOf("Buff", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("skill.pump_up.name");
        }
        if (skillName.IndexOf("Moon", StringComparison.OrdinalIgnoreCase) >= 0 ||
            skillName.IndexOf("Lunar", StringComparison.OrdinalIgnoreCase) >= 0 ||
            skillName.IndexOf("Shield", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            return Get("skill.lunar_shield.name");
        }

        return skillName;
    }

    public static string GetSkillDescription(SkillData skill)
    {
        if (skill == null) return string.Empty;

        switch (skill.EffectType)
        {
            case SpecialEffectType.Burn:
                return Get("skill.solar_burn.desc");
            case SpecialEffectType.AttackBuff:
                return Get("skill.pump_up.desc");
            case SpecialEffectType.Shield:
            case SpecialEffectType.Stun:
            case SpecialEffectType.Lifesteal:
                return Get("skill.lunar_shield.desc");
            default:
                return skill.Description;
        }
    }
}
