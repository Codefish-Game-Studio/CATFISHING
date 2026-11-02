using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    private const string PrefsKeyMasterVolume = "Catfishing_MasterVolume";
    private const string PrefsKeyMusicVolume = "Catfishing_MusicVolume";
    private const string PrefsKeySfxVolume = "Catfishing_SfxVolume";

    public static AudioManager Instance { get; private set; }

    [Header("Volume Configuration")]
    [Range(0f, 1f)]
    [SerializeField] private float _masterVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float _musicVolume = 0.8f;
    [Range(0f, 1f)]
    [SerializeField] private float _sfxVolume = 1f;

    [Header("Crossfade Settings")]
    [SerializeField] private float _defaultCrossfadeDuration = 0.5f;

    private AudioSource _musicSourceA;
    private AudioSource _musicSourceB;
    private AudioSource _activeMusicSource;
    private AudioSource _sfxSource;

    private readonly Dictionary<AudioTrack, AudioClip> _trackClips = new Dictionary<AudioTrack, AudioClip>();
    private readonly Dictionary<SoundEffect, AudioClip> _sfxClips = new Dictionary<SoundEffect, AudioClip>();

    private AudioTrack? _currentTrack;
    private Coroutine _crossfadeRoutine;
    private Coroutine _duckRoutine;

    public float MasterVolume
    {
        get => _masterVolume;
        set => SetMasterVolume(value);
    }

    public float MusicVolume
    {
        get => _musicVolume;
        set => SetMusicVolume(value);
    }

    public float SfxVolume
    {
        get => _sfxVolume;
        set => SetSfxVolume(value);
    }

    public float EffectiveMusicVolume => _masterVolume * _musicVolume;
    public float EffectiveSfxVolume => _masterVolume * _sfxVolume;
    public AudioTrack? CurrentTrack => _currentTrack;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoInitialize()
    {
        if (Instance == null)
        {
            GameObject audioManagerObject = new GameObject("AudioManager");
            audioManagerObject.AddComponent<AudioManager>();
            DontDestroyOnLoad(audioManagerObject);
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeAudioSources();
        LoadVolumePreferences();
        PreloadAudioClips();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Play track for the initially active scene if not already playing
        string activeSceneName = SceneManager.GetActiveScene().name;
        PlayTrackForScene(activeSceneName);
    }

    private void InitializeAudioSources()
    {
        _musicSourceA = gameObject.AddComponent<AudioSource>();
        _musicSourceA.playOnAwake = false;
        _musicSourceA.spatialBlend = 0f;
        _musicSourceA.loop = true;

        _musicSourceB = gameObject.AddComponent<AudioSource>();
        _musicSourceB.playOnAwake = false;
        _musicSourceB.spatialBlend = 0f;
        _musicSourceB.loop = true;

        _activeMusicSource = _musicSourceA;

        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.playOnAwake = false;
        _sfxSource.spatialBlend = 0f;
        _sfxSource.loop = false;
    }

    private void PreloadAudioClips()
    {
        foreach (AudioTrack track in Enum.GetValues(typeof(AudioTrack)))
        {
            AudioClip clip = Resources.Load<AudioClip>($"Audio/Tracks/{track}");
            if (clip != null)
            {
                _trackClips[track] = clip;
            }
            else
            {
                Debug.LogWarning($"[AudioManager] Track clip not found at path: Audio/Tracks/{track}");
            }
        }

        foreach (SoundEffect sfx in Enum.GetValues(typeof(SoundEffect)))
        {
            AudioClip clip = Resources.Load<AudioClip>($"Audio/SFX/{sfx}");
            if (clip != null)
            {
                _sfxClips[sfx] = clip;
            }
            else
            {
                Debug.LogWarning($"[AudioManager] SFX clip not found at path: Audio/SFX/{sfx}");
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayTrackForScene(scene.name);
    }

    public void PlayTrackForScene(string sceneName)
    {
        switch (sceneName)
        {
            case "MainMenu":
                PlayTrack(AudioTrack.TitleTrack, loop: true);
                break;

            case "Aquarium":
            case "Fishing":
                PlayTrack(AudioTrack.AquariumTrack, loop: true);
                break;

            case "Battle":
                PlayTrack(AudioTrack.BattleTrack, loop: true);
                break;

            case "Ending":
                PlayTrack(AudioTrack.EndingTrack, loop: false, fadeDuration: 0.1f);
                break;

            case "GameOver":
                PlayTrack(AudioTrack.GameOverTrack, loop: false, fadeDuration: 0.1f);
                break;

            default:
                // Stop music for scenes without a designated track (e.g. Intro)
                StopTrack(_defaultCrossfadeDuration);
                break;
        }
    }

    public void PlayTrack(AudioTrack track, bool loop = true, float fadeDuration = -1f)
    {
        float duration = fadeDuration >= 0f ? fadeDuration : _defaultCrossfadeDuration;

        // If currently playing the requested looping track, keep playing without interruption
        if (_currentTrack == track && _activeMusicSource != null && _activeMusicSource.isPlaying && loop)
        {
            return;
        }

        AudioClip clip = GetTrackClip(track);
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] Cannot play track '{track}' because AudioClip is missing.");
            return;
        }

        _currentTrack = track;

        if (_crossfadeRoutine != null)
        {
            StopCoroutine(_crossfadeRoutine);
        }

        if (_duckRoutine != null)
        {
            StopCoroutine(_duckRoutine);
            _duckRoutine = null;
        }

        _crossfadeRoutine = StartCoroutine(CrossfadeRoutine(clip, loop, duration));
    }

    public void PlayTrack(string trackName, bool loop = true, float fadeDuration = -1f)
    {
        if (Enum.TryParse(trackName, true, out AudioTrack track))
        {
            PlayTrack(track, loop, fadeDuration);
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Unknown track name: {trackName}");
        }
    }

    public void StopTrack(float fadeDuration = -1f)
    {
        _currentTrack = null;

        float duration = fadeDuration >= 0f ? fadeDuration : _defaultCrossfadeDuration;

        if (_crossfadeRoutine != null)
        {
            StopCoroutine(_crossfadeRoutine);
        }

        if (_duckRoutine != null)
        {
            StopCoroutine(_duckRoutine);
            _duckRoutine = null;
        }

        if (duration <= 0.01f)
        {
            if (_musicSourceA != null) { _musicSourceA.Stop(); _musicSourceA.clip = null; }
            if (_musicSourceB != null) { _musicSourceB.Stop(); _musicSourceB.clip = null; }
            return;
        }

        _crossfadeRoutine = StartCoroutine(FadeOutTrackRoutine(duration));
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip, bool loop, float fadeDuration)
    {
        AudioSource incoming = (_activeMusicSource == _musicSourceA) ? _musicSourceB : _musicSourceA;
        AudioSource outgoing = _activeMusicSource;

        incoming.clip = newClip;
        incoming.loop = loop;
        incoming.volume = 0f;
        incoming.Play();

        float targetVolume = EffectiveMusicVolume;

        if (fadeDuration <= 0.01f)
        {
            incoming.volume = targetVolume;
            if (outgoing != null)
            {
                outgoing.volume = 0f;
                outgoing.Stop();
                outgoing.clip = null;
            }

            _activeMusicSource = incoming;
            _crossfadeRoutine = null;
            yield break;
        }

        float elapsed = 0f;
        float startOutgoingVolume = (outgoing != null) ? outgoing.volume : 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);

            incoming.volume = Mathf.Lerp(0f, targetVolume, t);
            if (outgoing != null)
            {
                outgoing.volume = Mathf.Lerp(startOutgoingVolume, 0f, t);
            }

            yield return null;
        }

        incoming.volume = targetVolume;
        if (outgoing != null)
        {
            outgoing.volume = 0f;
            outgoing.Stop();
            outgoing.clip = null;
        }

        _activeMusicSource = incoming;
        _crossfadeRoutine = null;
    }

    private IEnumerator FadeOutTrackRoutine(float fadeDuration)
    {
        if (_activeMusicSource == null)
        {
            _crossfadeRoutine = null;
            yield break;
        }

        float elapsed = 0f;
        float startVolume = _activeMusicSource.volume;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            _activeMusicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
            yield return null;
        }

        _activeMusicSource.Stop();
        _activeMusicSource.clip = null;
        _activeMusicSource.volume = 0f;
        _crossfadeRoutine = null;
    }

    public void PlaySFX(SoundEffect sfx, float volumeMultiplier = 1f)
    {
        AudioClip clip = GetSFXClip(sfx);
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] Cannot play SFX '{sfx}' because AudioClip is missing.");
            return;
        }

        float volume = Mathf.Clamp01(EffectiveSfxVolume * volumeMultiplier);
        _sfxSource.PlayOneShot(clip, volume);
    }

    public void PlaySFX(string sfxName, float volumeMultiplier = 1f)
    {
        if (Enum.TryParse(sfxName, true, out SoundEffect sfx))
        {
            PlaySFX(sfx, volumeMultiplier);
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Unknown SFX name: {sfxName}");
        }
    }

    public void PlaySFXDelayed(SoundEffect sfx, float delaySeconds, float volumeMultiplier = 1f)
    {
        StartCoroutine(PlaySFXDelayedRoutine(sfx, delaySeconds, volumeMultiplier));
    }

    private IEnumerator PlaySFXDelayedRoutine(SoundEffect sfx, float delaySeconds, float volumeMultiplier)
    {
        if (delaySeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(delaySeconds);
        }

        PlaySFX(sfx, volumeMultiplier);
    }

    public void DuckMusic(float duckVolumeMultiplier = 0.3f, float duration = 1.5f)
    {
        if (_duckRoutine != null)
        {
            StopCoroutine(_duckRoutine);
        }

        _duckRoutine = StartCoroutine(DuckMusicRoutine(duckVolumeMultiplier, duration));
    }

    private IEnumerator DuckMusicRoutine(float duckVolumeMultiplier, float duration)
    {
        if (_activeMusicSource == null || !_activeMusicSource.isPlaying)
        {
            _duckRoutine = null;
            yield break;
        }

        float normalVolume = EffectiveMusicVolume;
        float targetDuckedVolume = normalVolume * Mathf.Clamp01(duckVolumeMultiplier);

        float fadeDownTime = 0.2f;
        float elapsed = 0f;

        while (elapsed < fadeDownTime)
        {
            elapsed += Time.unscaledDeltaTime;
            _activeMusicSource.volume = Mathf.Lerp(normalVolume, targetDuckedVolume, elapsed / fadeDownTime);
            yield return null;
        }

        _activeMusicSource.volume = targetDuckedVolume;

        float holdTime = Mathf.Max(0f, duration - (fadeDownTime * 2f));
        if (holdTime > 0f)
        {
            yield return new WaitForSecondsRealtime(holdTime);
        }

        float fadeUpTime = 0.3f;
        elapsed = 0f;

        while (elapsed < fadeUpTime)
        {
            elapsed += Time.unscaledDeltaTime;
            _activeMusicSource.volume = Mathf.Lerp(targetDuckedVolume, normalVolume, elapsed / fadeUpTime);
            yield return null;
        }

        _activeMusicSource.volume = normalVolume;
        _duckRoutine = null;
    }

    public AudioClip GetTrackClip(AudioTrack track)
    {
        if (_trackClips.TryGetValue(track, out AudioClip clip) && clip != null)
        {
            return clip;
        }

        clip = Resources.Load<AudioClip>($"Audio/Tracks/{track}");
        if (clip != null)
        {
            _trackClips[track] = clip;
        }

        return clip;
    }

    public AudioClip GetSFXClip(SoundEffect sfx)
    {
        if (_sfxClips.TryGetValue(sfx, out AudioClip clip) && clip != null)
        {
            return clip;
        }

        clip = Resources.Load<AudioClip>($"Audio/SFX/{sfx}");
        if (clip != null)
        {
            _sfxClips[sfx] = clip;
        }

        return clip;
    }

    public void SetMasterVolume(float volume)
    {
        _masterVolume = Mathf.Clamp01(volume);
        ApplyCurrentVolumes();
        PlayerPrefs.SetFloat(PrefsKeyMasterVolume, _masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float volume)
    {
        _musicVolume = Mathf.Clamp01(volume);
        ApplyCurrentVolumes();
        PlayerPrefs.SetFloat(PrefsKeyMusicVolume, _musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSfxVolume(float volume)
    {
        _sfxVolume = Mathf.Clamp01(volume);
        ApplyCurrentVolumes();
        PlayerPrefs.SetFloat(PrefsKeySfxVolume, _sfxVolume);
        PlayerPrefs.Save();
    }

    private void ApplyCurrentVolumes()
    {
        if (_activeMusicSource != null && _activeMusicSource.isPlaying && _crossfadeRoutine == null && _duckRoutine == null)
        {
            _activeMusicSource.volume = EffectiveMusicVolume;
        }
    }

    private void LoadVolumePreferences()
    {
        _masterVolume = PlayerPrefs.GetFloat(PrefsKeyMasterVolume, _masterVolume);
        _musicVolume = PlayerPrefs.GetFloat(PrefsKeyMusicVolume, _musicVolume);
        _sfxVolume = PlayerPrefs.GetFloat(PrefsKeySfxVolume, _sfxVolume);
    }
}
