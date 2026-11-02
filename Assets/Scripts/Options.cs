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

    public Slider MasterSlider => _masterSlider;
    public Slider MusicSlider => _musicSlider;
    public Slider SfxSlider => _sfxSlider;
    public Button CloseButton => _closeButton;

    void Awake()
    {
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
        SyncSlidersWithAudioManager();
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
