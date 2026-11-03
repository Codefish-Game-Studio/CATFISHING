using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

/// <summary>
/// Automatically binds a TextMeshProUGUI component to a localization table key.
/// Updates the text on start and whenever the game language changes.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedTMP : MonoBehaviour
{
    [Tooltip("The key in the GameStrings localization table.")]
    [SerializeField] private string _tableKey;

    private TextMeshProUGUI _textComponent;
    private object[] _formatArguments;

    public string TableKey
    {
        get => _tableKey;
        set
        {
            _tableKey = value;
            UpdateText();
        }
    }

    void Awake()
    {
        EnsureTextComponent();
    }

    void OnEnable()
    {
        EnsureTextComponent();
        LocalizationManager.OnLanguageChanged += HandleLanguageChanged;

        try
        {
            if (LocalizationSettings.HasSettings)
            {
                LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
            }
        }
        catch
        {
            // LocalizationSettings may not be initialized yet
        }

        UpdateText();
    }

    void OnDisable()
    {
        LocalizationManager.OnLanguageChanged -= HandleLanguageChanged;

        try
        {
            if (LocalizationSettings.HasSettings)
            {
                LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
            }
        }
        catch
        {
            // Ignore if settings unavailable during teardown
        }
    }

    private void EnsureTextComponent()
    {
        if (_textComponent == null)
        {
            _textComponent = GetComponent<TextMeshProUGUI>();
        }
    }

    private void HandleLanguageChanged()
    {
        UpdateText();
    }

    private void HandleLocaleChanged(Locale locale)
    {
        UpdateText();
    }

    public void SetKey(string key, params object[] args)
    {
        _tableKey = key;
        _formatArguments = args;
        UpdateText();
    }

    public void UpdateText()
    {
        EnsureTextComponent();
        if (_textComponent == null || string.IsNullOrEmpty(_tableKey)) return;

        string localizedString = LocalizationManager.Get(_tableKey, _formatArguments);
        if (!string.IsNullOrEmpty(localizedString))
        {
            _textComponent.text = localizedString;
        }
    }
}
