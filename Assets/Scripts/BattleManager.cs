using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum BattleState
{
    Intro,
    PlayerTurn,
    PlayerActing,
    EnemyTurn,
    EnemyActing,
    VictoryPrompt,
    BattleWon,
    BattleLost
}

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("UI Reference")]
    [SerializeField] private BattleUI _battleUI;

    [Header("Combatants Configuration")]
    [SerializeField] private PlayerData _playerData;
    [Tooltip("Used when running the Battle scene directly without entering through the Aquarium scene.")]
    [SerializeField] private FishData _fallbackOpponent;

    [Header("Game Events (ScriptableObjects)")]
    [SerializeField] private GameEvent _onBattleWonEvent;
    [SerializeField] private GameEvent _onBattleLostEvent;

    // Domain Events (Decoupled Observers)
    public static event System.Action OnPlayerAttacked;
    public static event System.Action OnEnemyAttacked;
    public static event System.Action OnCombatantHealed;
    public static event System.Action<SkillData> OnSpecialSkillUsed;
    public static event System.Action OnFishDefeated;
    public static event System.Action OnCatVictoryCelebration;

    private BattleCombatant _player;
    private BattleCombatant _enemy;
    private EnemyBattleAI _enemyAI;
    private FishData _currentOpponentData;
    private BattleState _state = BattleState.Intro;
    private bool _promptAnswered;
    private bool _promptChoice;

    public BattleCombatant Player => _player;
    public BattleCombatant Enemy => _enemy;
    public BattleState State => _state;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;

        if (GetComponent<BattleAudioObserver>() == null)
        {
            gameObject.AddComponent<BattleAudioObserver>();
        }
    }

    void Start()
    {
        InitializeBattle();
    }

    private void InitializeBattle()
    {
        _enemyAI = new EnemyBattleAI();

        if (_battleUI == null)
        {
            _battleUI = FindObjectOfType<BattleUI>();
        }

        // Resolve PlayerData
        if (_playerData == null && GameManager.Instance != null && GameManager.Instance.PlayerData != null)
        {
            _playerData = GameManager.Instance.PlayerData;
        }

        if (_playerData == null)
        {
            _playerData = Resources.Load<PlayerData>("Objects/Player/PlayerData");
        }

        string playerName = _playerData != null ? LocalizationManager.GetPlayerName(_playerData) : LocalizationManager.Get("entity.player.cat");
        int playerHp = _playerData != null ? _playerData.Hp : 150;
        int playerAttack = _playerData != null ? _playerData.Attack : 25;
        int playerHeal = _playerData != null ? _playerData.Heal : 20;
        Sprite playerSprite = _playerData != null ? _playerData.BattleSprite : null;
        RuntimeAnimatorController playerController = _playerData != null ? _playerData.AnimatorController : null;

        // Resolve Opponent FishData
        if (GameManager.Instance != null && GameManager.Instance.CurrentOpponent != null)
        {
            _currentOpponentData = GameManager.Instance.CurrentOpponent;
        }
        else
        {
            _currentOpponentData = _fallbackOpponent;
            if (_currentOpponentData == null)
            {
                _currentOpponentData = Resources.Load<FishData>("Objects/Fishes/SunFish");
            }
        }

        string enemyName = _currentOpponentData != null ? LocalizationManager.GetFishName(_currentOpponentData) : LocalizationManager.Get("entity.fish.wild_fish");
        int enemyHp = (_currentOpponentData != null && _currentOpponentData.Hp > 0) ? _currentOpponentData.Hp : 90;
        int enemyAttack = (_currentOpponentData != null && _currentOpponentData.Attack > 0) ? _currentOpponentData.Attack : 25;
        int enemyHeal = _currentOpponentData != null ? _currentOpponentData.Heal : 10;
        SkillData enemySpecial = _currentOpponentData != null ? _currentOpponentData.SpecialSkill : null;
        Sprite enemySprite = _currentOpponentData != null ? _currentOpponentData.BattleSprite : null;
        RuntimeAnimatorController enemyController = _currentOpponentData != null ? _currentOpponentData.AnimatorController : null;

        // Initialize Player combatant
        SkillData playerSpecial = null;
        if (GameManager.Instance != null && GameManager.Instance.PlayerSpecialSkill != null)
        {
            playerSpecial = GameManager.Instance.PlayerSpecialSkill;
        }

        _player = new BattleCombatant(playerName, playerHp, playerAttack, playerHeal, playerSpecial, playerSprite);

        // Initialize Enemy combatant
        _enemy = new BattleCombatant(enemyName, enemyHp, enemyAttack, enemyHeal, enemySpecial, enemySprite);

        // Connect UI listeners and callbacks
        if (_battleUI != null)
        {
            _player.OnHpChanged += _battleUI.AnimatePlayerHp;
            _enemy.OnHpChanged += _battleUI.AnimateEnemyHp;

            if (_battleUI.AttackButton != null)
            {
                _battleUI.AttackButton.onClick.RemoveAllListeners();
                _battleUI.AttackButton.onClick.AddListener(() => OnPlayerActionSelected(SkillType.Attack));
            }

            if (_battleUI.HealButton != null)
            {
                _battleUI.HealButton.onClick.RemoveAllListeners();
                _battleUI.HealButton.onClick.AddListener(() => OnPlayerActionSelected(SkillType.Heal));
            }

            if (_battleUI.SpecialButton != null)
            {
                _battleUI.SpecialButton.onClick.RemoveAllListeners();
                _battleUI.SpecialButton.onClick.AddListener(() => OnPlayerActionSelected(SkillType.Special));
            }

            _battleUI.InitializeCombatants(_player, _enemy, playerController, enemyController);
        }

        StartCoroutine(BattleIntroRoutine());
    }

    private IEnumerator BattleIntroRoutine()
    {
        _state = BattleState.Intro;
        if (_battleUI != null)
        {
            _battleUI.SetActionButtonsInteractable(false, false);
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.wild_appeared", _enemy.Name), 1.2f);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }

        StartCoroutine(PlayerTurnRoutine());
    }

    private IEnumerator PlayerTurnRoutine()
    {
        if (_state == BattleState.BattleWon || _state == BattleState.BattleLost)
        {
            yield break;
        }

        _state = BattleState.PlayerTurn;

        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Ready");
        }

        // Process Player Turn Start Effects (Burn, Stun)
        if (_player.IsBurning)
        {
            _player.TickBurn(out string burnMsg);
            if (!string.IsNullOrEmpty(burnMsg) && _battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(burnMsg, 1.0f);
            }

            if (_player.IsDefeated)
            {
                StartCoroutine(BattleLostRoutine());
                yield break;
            }
        }

        if (_player.IsStunned)
        {
            _player.TickStun(out string stunMsg);
            if (!string.IsNullOrEmpty(stunMsg) && _battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(stunMsg, 1.2f);
            }

            StartCoroutine(EnemyTurnRoutine());
            yield break;
        }

        if (_battleUI != null)
        {
            bool hasSpecial = (_player.SpecialSkill != null);
            _battleUI.SetActionButtonsInteractable(true, hasSpecial);
            _battleUI.UpdateSpecialButton(_player.SpecialSkill);
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.what_will_do", _player.Name), 0.4f);
        }
    }

    public void OnPlayerActionSelected(SkillType actionType)
    {
        if (_state != BattleState.PlayerTurn) return;

        if (_battleUI != null)
        {
            _battleUI.SetActionButtonsInteractable(false, false);
        }

        _state = BattleState.PlayerActing;
        StartCoroutine(ExecutePlayerActionRoutine(actionType));
    }

    private IEnumerator ExecutePlayerActionRoutine(SkillType actionType)
    {
        switch (actionType)
        {
            case SkillType.Attack:
                yield return ExecutePlayerBasicAttackRoutine();
                break;

            case SkillType.Heal:
                yield return ExecutePlayerHealRoutine();
                break;

            case SkillType.Special:
                if (_player.SpecialSkill != null)
                {
                    yield return ExecutePlayerSpecialSkillRoutine(_player.SpecialSkill);
                }
                break;
        }

        if (_enemy.IsDefeated)
        {
            StartCoroutine(BattleWonRoutine());
            yield break;
        }

        yield return new WaitForSeconds(0.4f);
        StartCoroutine(EnemyTurnRoutine());
    }

    private IEnumerator ExecutePlayerBasicAttackRoutine()
    {
        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Scratching");
        }

        OnPlayerAttacked?.Invoke();

        int rawDamage = _player.CalculateBasicAttackDamage(out bool buffConsumed);

        if (buffConsumed && _battleUI != null)
        {
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.player_buff_empowered", _player.Name), 0.8f);
        }

        yield return new WaitForSeconds(0.4f);

        int damageDealt = _enemy.TakeDamage(rawDamage, out bool wasShielded);

        if (wasShielded)
        {
            if (_battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.shield_absorbed", _enemy.Name), 1.2f);
            }
        }
        else
        {
            if (_battleUI != null)
            {
                StartCoroutine(_battleUI.PlayHitFeedback(false));
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.player_scratched", _player.Name, _enemy.Name, damageDealt), 1.2f);
            }
        }

        yield return new WaitForSeconds(0.3f);
        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Ready");
        }
    }

    private IEnumerator ExecutePlayerHealRoutine()
    {
        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Licking");
        }

        OnCombatantHealed?.Invoke();

        int healed = _player.Heal(_player.BaseHeal);
        yield return new WaitForSeconds(0.4f);

        if (_battleUI != null)
        {
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.player_groomed", _player.Name, healed), 1.2f);
            _battleUI.PlayPlayerAnimation("Ready");
        }
    }

    private IEnumerator ExecutePlayerSpecialSkillRoutine(SkillData skill)
    {
        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Special");
        }

        yield return new WaitForSeconds(0.4f);
        yield return ExecuteSpecialSkillEffectRoutine(_player, _enemy, skill);

        yield return new WaitForSeconds(0.3f);
        if (_battleUI != null)
        {
            _battleUI.PlayPlayerAnimation("Ready");
        }
    }

    private IEnumerator EnemyTurnRoutine()
    {
        if (_state == BattleState.BattleWon || _state == BattleState.BattleLost)
        {
            yield break;
        }

        _state = BattleState.EnemyTurn;
        if (_battleUI != null)
        {
            _battleUI.SetActionButtonsInteractable(false, false);
        }

        // Process Enemy Turn Start Effects (Burn, Stun)
        if (_enemy.IsBurning)
        {
            _enemy.TickBurn(out string burnMsg);
            if (!string.IsNullOrEmpty(burnMsg) && _battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(burnMsg, 1.0f);
            }

            if (_enemy.IsDefeated)
            {
                StartCoroutine(BattleWonRoutine());
                yield break;
            }
        }

        if (_enemy.IsStunned)
        {
            _enemy.TickStun(out string stunMsg);
            if (!string.IsNullOrEmpty(stunMsg) && _battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(stunMsg, 1.2f);
            }

            StartCoroutine(PlayerTurnRoutine());
            yield break;
        }

        _state = BattleState.EnemyActing;
        SkillType enemyAction = _enemyAI.DecideAction(_enemy, _player);

        switch (enemyAction)
        {
            case SkillType.Attack:
                yield return ExecuteEnemyBasicAttackRoutine();
                break;

            case SkillType.Heal:
                yield return ExecuteEnemyHealRoutine();
                break;

            case SkillType.Special:
                if (_enemy.SpecialSkill != null)
                {
                    yield return ExecuteSpecialSkillEffectRoutine(_enemy, _player, _enemy.SpecialSkill);
                }
                else
                {
                    yield return ExecuteEnemyBasicAttackRoutine();
                }
                break;
        }

        if (_player.IsDefeated)
        {
            StartCoroutine(BattleLostRoutine());
            yield break;
        }

        yield return new WaitForSeconds(0.6f);
        StartCoroutine(PlayerTurnRoutine());
    }

    private IEnumerator ExecuteEnemyBasicAttackRoutine()
    {
        OnEnemyAttacked?.Invoke();

        int rawDamage = _enemy.CalculateBasicAttackDamage(out bool buffConsumed);

        if (buffConsumed && _battleUI != null)
        {
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.enemy_buff_empowered", _enemy.Name), 0.8f);
        }

        int damageDealt = _player.TakeDamage(rawDamage, out bool wasShielded);

        if (wasShielded)
        {
            if (_battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.shield_absorbed", _player.Name), 1.2f);
            }
        }
        else
        {
            if (_battleUI != null)
            {
                StartCoroutine(_battleUI.PlayHitFeedback(true));
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.enemy_attacked", _enemy.Name, damageDealt, _player.Name), 1.2f);
            }
        }
    }

    private IEnumerator ExecuteEnemyHealRoutine()
    {
        OnCombatantHealed?.Invoke();

        int healed = _enemy.Heal(_enemy.BaseHeal);
        if (_battleUI != null)
        {
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.enemy_healed", _enemy.Name, healed), 1.2f);
        }
    }

    private IEnumerator ExecuteSpecialSkillEffectRoutine(BattleCombatant user, BattleCombatant target, SkillData skill)
    {
        OnSpecialSkillUsed?.Invoke(skill);
        string skillName = LocalizationManager.GetSkillName(skill);

        switch (skill.EffectType)
        {
            case SpecialEffectType.Burn:
                target.ApplyBurn(skill.BurnTurns, skill.BurnDamagePerTurn);
                if (_battleUI != null)
                {
                    yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_burn", user.Name, skillName, target.Name, skill.BurnTurns), 1.4f);
                }
                break;

            case SpecialEffectType.AttackBuff:
                user.ApplyAttackBuff(skill.AttackBuffPercent);
                if (_battleUI != null)
                {
                    yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_buff", user.Name, skillName, skill.AttackBuffPercent), 1.4f);
                }
                break;

            case SpecialEffectType.Shield:
                user.ApplyShield();
                if (_battleUI != null)
                {
                    yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_shield", user.Name, skillName), 1.4f);
                }
                break;

            case SpecialEffectType.Stun:
                target.ApplyStun(skill.EffectDurationTurns);
                if (_battleUI != null)
                {
                    yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_stun", user.Name, skillName, target.Name), 1.4f);
                }
                break;

            case SpecialEffectType.Lifesteal:
                int damage = target.TakeDamage(skill.BaseValue, out bool wasShielded);
                if (wasShielded)
                {
                    if (_battleUI != null)
                    {
                        yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.shield_blocked_drain", target.Name), 1.2f);
                    }
                }
                else
                {
                    int drained = Mathf.RoundToInt(damage * (skill.LifestealPercent / 100f));
                    user.Heal(drained);
                    if (_battleUI != null)
                    {
                        StartCoroutine(_battleUI.PlayHitFeedback(target == _player));
                        yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_drain", user.Name, skillName, damage, drained), 1.4f);
                    }
                }
                break;

            default:
                if (_battleUI != null)
                {
                    yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.special_generic", user.Name, skillName), 1.0f);
                }
                break;
        }
    }

    private IEnumerator BattleLostRoutine()
    {
        _state = BattleState.BattleLost;

        _onBattleLostEvent?.TriggerEvent();

        if (_battleUI != null)
        {
            _battleUI.SetActionButtonsInteractable(false, false);
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.player_defeated", _player.Name), 2.0f);
        }
        else
        {
            yield return new WaitForSeconds(2.0f);
        }

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(Scenes.GameOver);
        }
        else
        {
            SceneManager.LoadScene(Scenes.GameOver.ToString());
        }
    }

    private IEnumerator BattleWonRoutine()
    {
        _state = BattleState.BattleWon;

        _onBattleWonEvent?.TriggerEvent();

        OnFishDefeated?.Invoke();

        if (_battleUI != null)
        {
            _battleUI.SetActionButtonsInteractable(false, false);
            _battleUI.PlayPlayerAnimation("Victory");
            OnCatVictoryCelebration?.Invoke();
            yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.enemy_defeated", _enemy.Name), 1.5f);
        }
        else
        {
            OnCatVictoryCelebration?.Invoke();
        }

        // Show learn special prompt if the defeated fish has a special
        if (_enemy.SpecialSkill != null && _battleUI != null)
        {
            _state = BattleState.VictoryPrompt;
            _promptAnswered = false;
            string specialSkillName = LocalizationManager.GetSkillName(_enemy.SpecialSkill);

            _battleUI.ShowPrompt(specialSkillName, _enemy.Name, (choice) =>
            {
                _promptChoice = choice;
                _promptAnswered = true;
            });

            while (!_promptAnswered)
            {
                yield return null;
            }

            if (_promptChoice)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.LearnSpecialSkill(_enemy.SpecialSkill);
                }
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.learned_skill", _player.Name, specialSkillName), 1.5f);
            }
            else
            {
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.not_learned_skill", _player.Name), 1.2f);
            }
        }

        // Mark defeated fish in GameManager
        if (_currentOpponentData != null && GameManager.Instance != null)
        {
            GameManager.Instance.MarkFishDefeated(_currentOpponentData);
        }

        yield return new WaitForSeconds(0.8f);

        // Check if all 3 fishes are defeated
        if (GameManager.Instance != null && GameManager.Instance.AreAllFishesDefeated())
        {
            GameManager.Instance.ClearSavedGame();

            if (_battleUI != null)
            {
                yield return _battleUI.DisplayLogMessage(LocalizationManager.Get("battle.log.all_fishes_defeated"), 1.8f);
            }

            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(Scenes.Ending);
            }
            else
            {
                SceneManager.LoadScene(Scenes.Ending.ToString());
            }
        }
        else
        {
            ReturnToFishing();
        }
    }

    private void ReturnToFishing()
    {
        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(Scenes.Aquarium);
        }
        else
        {
            SceneManager.LoadScene(Scenes.Aquarium.ToString());
        }
    }
}
