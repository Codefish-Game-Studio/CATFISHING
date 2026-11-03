using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    [Header("Audio Sliders")]
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _musicSlider;
    [SerializeField] private Slider _sfxSlider;

    [Header("Buttons")]
    [SerializeField] private Button _closeButton;

    [Header("Language Selection")]
    [SerializeField] private Button _languageButton;
    [SerializeField] private TMPro.TextMeshProUGUI _languageButtonText;

    private float _lastLanguageClickTime;

    public Slider MasterSlider => _masterSlider;
    public Slider MusicSlider => _musicSlider;
    public Slider SfxSlider => _sfxSlider;
    public Button CloseButton => _closeButton;
    public Button LanguageButton => _languageButton;
    public TMPro.TextMeshProUGUI LanguageButtonText => _languageButtonText;

    void Awake()
    {
        EnsureReferences();

        if (_languageButton != null)
        {
            _languageButton.onClick.RemoveListener(OnLanguageButtonClicked);
            _languageButton.onClick.AddListener(OnLanguageButtonClicked);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveListener(Close);
            _closeButton.onClick.AddListener(Close);
        }

        if (_masterSlider != null)
        {
            _masterSlider.onValueChanged.RemoveListener(OnMasterVolumeChanged);
            _masterSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        }

        if (_musicSlider != null)
        {
            _musicSlider.onValueChanged.RemoveListener(OnMusicVolumeChanged);
            _musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        }

        if (_sfxSlider != null)
        {
            _sfxSlider.onValueChanged.RemoveListener(OnSfxVolumeChanged);
            _sfxSlider.onValueChanged.AddListener(OnSfxVolumeChanged);
        }
    }

    void OnEnable()
    {
        EnsureReferences();
        SyncSlidersWithAudioManager();
        UpdateLanguageButtonText();
        LocalizationManager.OnLanguageChanged += UpdateLanguageButtonText;
    }

    void OnDisable()
    {
        LocalizationManager.OnLanguageChanged -= UpdateLanguageButtonText;
    }

    private void EnsureReferences()
    {
        if (_languageButton == null)
        {
            Transform btnTransform = transform.Find("ContentBox/LanguageButton");
            if (btnTransform != null)
            {
                _languageButton = btnTransform.GetComponent<Button>();
            }
        }

        if (_languageButtonText == null && _languageButton != null)
        {
            _languageButtonText = _languageButton.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        }
    }

    public void OnLanguageButtonClicked()
    {
        EnsureReferences();

        // Debounce to prevent multiple invocations in the same frame (e.g. if both persistent and runtime listeners fire)
        if (Time.unscaledTime - _lastLanguageClickTime < 0.25f)
        {
            return;
        }
        _lastLanguageClickTime = Time.unscaledTime;

        LocalizationManager.CycleLanguage();
        UpdateLanguageButtonText();
    }

    private void UpdateLanguageButtonText()
    {
        EnsureReferences();
        if (_languageButtonText != null)
        {
            string langName = LocalizationManager.CurrentLanguage == LocalizationManager.LocalePortuguese ? "Português" : "English";
            _languageButtonText.text = $"{LocalizationManager.Get("ui.options.language")}: {langName}";
        }
    }

    public void SyncSlidersWithAudioManager()
    {
        if (AudioManager.Instance != null)
        {
            if (_masterSlider != null)
            {
                _masterSlider.SetValueWithoutNotify(AudioManager.Instance.MasterVolume);
            }

            if (_musicSlider != null)
            {
                _musicSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.SetValueWithoutNotify(AudioManager.Instance.SfxVolume);
            }
        }
        else
        {
            if (_masterSlider != null)
            {
                _masterSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Catfishing_MasterVolume", 1f));
            }

            if (_musicSlider != null)
            {
                _musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Catfishing_MusicVolume", 0.8f));
            }

            if (_sfxSlider != null)
            {
                _sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("Catfishing_SfxVolume", 1f));
            }
        }
    }

    public void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }
    }

    public void OnMusicVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }
    }

    public void OnSfxVolumeChanged(float value)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSfxVolume(value);
        }
    }

    public void Open()
    {
        gameObject.SetActive(true);
        SyncSlidersWithAudioManager();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
}
