using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    [Header("Player HUD")]
    [SerializeField] private TextMeshProUGUI _playerNameText;
    [SerializeField] private Image _playerHpBarFill;
    [SerializeField] private TextMeshProUGUI _playerHpText;
    [SerializeField] private Image _playerVisual;
    [SerializeField] private Animator _playerAnimator;

    [Header("Enemy HUD")]
    [SerializeField] private TextMeshProUGUI _enemyNameText;
    [SerializeField] private Image _enemyHpBarFill;
    [SerializeField] private TextMeshProUGUI _enemyHpText;
    [SerializeField] private Image _enemyVisual;
    [SerializeField] private Animator _enemyAnimator;

    [Header("Combat Log")]
    [SerializeField] private TextMeshProUGUI _combatLogText;
    [SerializeField] private float _typewriterSpeed = 0.02f;

    [Header("Action Buttons")]
    [SerializeField] private Button _attackButton;
    [SerializeField] private Button _healButton;
    [SerializeField] private Button _specialButton;
    [SerializeField] private TextMeshProUGUI _specialButtonLabel;

    [Header("Learn Skill Prompt")]
    [SerializeField] private GameObject _promptPanel;
    [SerializeField] private TextMeshProUGUI _promptQuestionText;
    [SerializeField] private Button _promptYesButton;
    [SerializeField] private Button _promptNoButton;

    private Coroutine _playerHpRoutine;
    private Coroutine _enemyHpRoutine;
    private Coroutine _logRoutine;
    private Action<bool> _promptCallback;

    public Button AttackButton => _attackButton;
    public Button HealButton => _healButton;
    public Button SpecialButton => _specialButton;

    void Awake()
    {
        EnsureEventSystem();

        if (_playerAnimator == null && _playerVisual != null)
        {
            _playerAnimator = _playerVisual.GetComponent<Animator>();
        }

        if (_enemyAnimator == null && _enemyVisual != null)
        {
            _enemyAnimator = _enemyVisual.GetComponent<Animator>();
        }

        if (_promptYesButton != null)
        {
            _promptYesButton.onClick.RemoveAllListeners();
            _promptYesButton.onClick.AddListener(() => OnPromptSelected(true));
        }

        if (_promptNoButton != null)
        {
            _promptNoButton.onClick.RemoveAllListeners();
            _promptNoButton.onClick.AddListener(() => OnPromptSelected(false));
        }

        if (_promptPanel != null)
        {
            _promptPanel.SetActive(false);
        }
    }

    private void EnsureEventSystem()
    {
        if (EventSystem.current == null && FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }
    }

    public void InitializeCombatants(
        BattleCombatant player,
        BattleCombatant enemy,
        RuntimeAnimatorController playerController,
        RuntimeAnimatorController enemyController)
    {
        if (_playerNameText != null) _playerNameText.text = player.Name;
        if (_enemyNameText != null) _enemyNameText.text = enemy.Name;

        // Player visual & animation setup
        if (_playerVisual != null && player.CombatantSprite != null)
        {
            _playerVisual.sprite = player.CombatantSprite;
        }

        if (_playerAnimator == null && _playerVisual != null)
        {
            _playerAnimator = _playerVisual.GetComponent<Animator>();
        }

        if (_playerAnimator != null && playerController != null)
        {
            _playerAnimator.runtimeAnimatorController = playerController;
            _playerAnimator.enabled = true;
            _playerAnimator.Play("Ready", 0, 0f);
        }

        // Enemy visual & animation setup
        if (_enemyVisual != null && enemy.CombatantSprite != null)
        {
            _enemyVisual.sprite = enemy.CombatantSprite;
        }

        if (_enemyAnimator == null && _enemyVisual != null)
        {
            _enemyAnimator = _enemyVisual.GetComponent<Animator>();
        }

        if (_enemyAnimator != null && enemyController != null)
        {
            _enemyAnimator.runtimeAnimatorController = enemyController;
            _enemyAnimator.enabled = true;
            _enemyAnimator.Play("Ready", 0, 0f);
        }

        UpdatePlayerHpImmediate(player.CurrentHp, player.MaxHp);
        UpdateEnemyHpImmediate(enemy.CurrentHp, enemy.MaxHp);

        UpdateSpecialButton(player.SpecialSkill);
    }

    public void PlayPlayerAnimation(string stateName)
    {
        if (_playerAnimator == null && _playerVisual != null)
        {
            _playerAnimator = _playerVisual.GetComponent<Animator>();
        }

        if (_playerAnimator != null && _playerAnimator.isActiveAndEnabled)
        {
            _playerAnimator.Play(stateName, 0, 0f);
        }
    }

    public void PlayEnemyAnimation(string stateName)
    {
        if (_enemyAnimator == null && _enemyVisual != null)
        {
            _enemyAnimator = _enemyVisual.GetComponent<Animator>();
        }

        if (_enemyAnimator != null && _enemyAnimator.isActiveAndEnabled)
        {
            _enemyAnimator.Play(stateName, 0, 0f);
        }
    }

    public void UpdatePlayerHpImmediate(int current, int max)
    {
        if (_playerHpBarFill != null)
        {
            _playerHpBarFill.fillAmount = (float)current / max;
        }

        if (_playerHpText != null)
        {
            _playerHpText.text = $"{current} / {max}";
        }
    }

    public void UpdateEnemyHpImmediate(int current, int max)
    {
        if (_enemyHpBarFill != null)
        {
            _enemyHpBarFill.fillAmount = (float)current / max;
        }

        if (_enemyHpText != null)
        {
            _enemyHpText.text = $"{current} / {max}";
        }
    }

    public void AnimatePlayerHp(int current, int max)
    {
        if (_playerHpRoutine != null) StopCoroutine(_playerHpRoutine);
        _playerHpRoutine = StartCoroutine(AnimateHpFillRoutine(_playerHpBarFill, _playerHpText, current, max));
    }

    public void AnimateEnemyHp(int current, int max)
    {
        if (_enemyHpRoutine != null) StopCoroutine(_enemyHpRoutine);
        _enemyHpRoutine = StartCoroutine(AnimateHpFillRoutine(_enemyHpBarFill, _enemyHpText, current, max));
    }

    private IEnumerator AnimateHpFillRoutine(Image barFill, TextMeshProUGUI text, int targetHp, int maxHp)
    {
        if (barFill == null) yield break;

        float startFill = barFill.fillAmount;
        float targetFill = Mathf.Clamp01((float)targetHp / maxHp);
        float elapsed = 0f;
        float duration = 0.45f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float fill = Mathf.Lerp(startFill, targetFill, elapsed / duration);
            barFill.fillAmount = fill;
            if (text != null)
            {
                int currentNumber = Mathf.RoundToInt(fill * maxHp);
                text.text = $"{currentNumber} / {maxHp}";
            }
            yield return null;
        }

        barFill.fillAmount = targetFill;
        if (text != null)
        {
            text.text = $"{targetHp} / {maxHp}";
        }
    }

    public void SetActionButtonsInteractable(bool interactable, bool canUseSpecial)
    {
        if (_attackButton != null) _attackButton.interactable = interactable;
        if (_healButton != null) _healButton.interactable = interactable;
        if (_specialButton != null) _specialButton.interactable = interactable && canUseSpecial;
    }

    public void UpdateSpecialButton(SkillData specialSkill)
    {
        if (_specialButtonLabel != null)
        {
            _specialButtonLabel.text = specialSkill != null ? specialSkill.SkillName : "Special";
        }

        if (_specialButton != null)
        {
            _specialButton.interactable = (specialSkill != null);
        }
    }

    public Coroutine DisplayLogMessage(string message, float holdDuration = 1.0f)
    {
        if (_logRoutine != null) StopCoroutine(_logRoutine);
        _logRoutine = StartCoroutine(DisplayLogRoutine(message, holdDuration));
        return _logRoutine;
    }

    private IEnumerator DisplayLogRoutine(string message, float holdDuration)
    {
        if (_combatLogText == null) yield break;

        _combatLogText.text = string.Empty;

        for (int i = 0; i < message.Length; i++)
        {
            _combatLogText.text += message[i];
            if (_typewriterSpeed > 0f)
            {
                yield return new WaitForSeconds(_typewriterSpeed);
            }
        }

        yield return new WaitForSeconds(holdDuration);
    }

    public void ShowPrompt(string specialSkillName, string fishName, Action<bool> callback)
    {
        _promptCallback = callback;
        if (_promptQuestionText != null)
        {
            _promptQuestionText.text = $"Do you want to learn {specialSkillName} from {fishName}?";
        }

        if (_promptPanel != null)
        {
            _promptPanel.SetActive(true);
        }
    }

    private void OnPromptSelected(bool choice)
    {
        if (_promptPanel != null)
        {
            _promptPanel.SetActive(false);
        }

        _promptCallback?.Invoke(choice);
    }

    public IEnumerator PlayHitFeedback(bool isPlayer)
    {
        Image targetVisual = isPlayer ? _playerVisual : _enemyVisual;
        if (targetVisual == null) yield break;

        Color originalColor = targetVisual.color;
        Vector3 originalPos = targetVisual.rectTransform.localPosition;

        for (int i = 0; i < 3; i++)
        {
            targetVisual.color = Color.red;
            targetVisual.rectTransform.localPosition = originalPos + new Vector3(UnityEngine.Random.Range(-8f, 8f), 0f, 0f);
            yield return new WaitForSeconds(0.04f);

            targetVisual.color = originalColor;
            targetVisual.rectTransform.localPosition = originalPos;
            yield return new WaitForSeconds(0.04f);
        }

        targetVisual.color = originalColor;
        targetVisual.rectTransform.localPosition = originalPos;
    }

    public void OnMouseOver(GameObject button)
    {
        button.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    }

    public void OnMouseExit(GameObject button)
    {
        button.transform.localScale = new Vector3(1, 1, 1);
    }
}
