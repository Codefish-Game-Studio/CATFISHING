using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private const string PrefsKeyHasSavedGame = "Catfishing_HasSavedGame";
    private const string PrefsKeyDefeatedFishIds = "Catfishing_DefeatedFishIds";
    private const string PrefsKeySpecialSkill = "Catfishing_SpecialSkill";

    public static GameManager Instance { get; private set; }

    [SerializeField] private List<FishData> _availableFishes;
    [SerializeField] private Transform _fishSpawnPoint;
    [SerializeField] private PlayerData _playerData;

    private HashSet<int> _defeatedFishIds = new HashSet<int>();
    private FishData _currentOpponent;
    private SkillData _playerSpecialSkill;

    public FishData CurrentOpponent => _currentOpponent;
    public SkillData PlayerSpecialSkill => _playerSpecialSkill;
    public PlayerData PlayerData => _playerData;
    public IReadOnlyCollection<int> DefeatedFishIds => _defeatedFishIds;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_availableFishes == null || _availableFishes.Count == 0)
        {
            FishData[] loadedFishes = Resources.LoadAll<FishData>("Objects/Fishes");
            if (loadedFishes != null && loadedFishes.Length > 0)
            {
                _availableFishes = new List<FishData>(loadedFishes);
            }
        }

        if (_playerData == null)
        {
            _playerData = Resources.Load<PlayerData>("Objects/Player/PlayerData");
        }

        if (HasSavedGame())
        {
            LoadGame();
        }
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
        if (SceneManager.GetActiveScene().name == Scenes.Aquarium.ToString() || SceneManager.GetActiveScene().name == "Fishing")
        {
            if (HasSavedGame() && _defeatedFishIds.Count == 0)
            {
                LoadGame();
            }

            SpawnUndefeatedFishes();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == Scenes.MainMenu.ToString())
        {
            if (AreAllFishesDefeated() || !HasSavedGame())
            {
                ResetGame();
            }
        }
        else if (scene.name == Scenes.Aquarium.ToString() || scene.name == "Fishing")
        {
            _currentOpponent = null;

            if (HasSavedGame() && _defeatedFishIds.Count == 0)
            {
                LoadGame();
            }

            // Re-find spawn point in the newly loaded Aquarium scene
            GameObject spawnObj = GameObject.Find("FishSpawnPoint");
            if (spawnObj != null)
            {
                _fishSpawnPoint = spawnObj.transform;
            }

            SpawnUndefeatedFishes();
        }
    }

    void OnApplicationQuit()
    {
        if (!AreAllFishesDefeated())
        {
            SaveGame();
        }
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && !AreAllFishesDefeated())
        {
            SaveGame();
        }
    }

    public void SpawnUndefeatedFishes()
    {
        if (_availableFishes == null) return;

        // Clean up any existing fish instances in the scene to avoid duplicates on reload
        FishBehaviour[] existingFish = FindObjectsOfType<FishBehaviour>();
        foreach (var f in existingFish)
        {
            Destroy(f.gameObject);
        }

        Vector3 spawnPos = _fishSpawnPoint != null ? _fishSpawnPoint.position : Vector3.zero;

        foreach (var fish in _availableFishes)
        {
            if (fish == null) continue;
            if (_defeatedFishIds.Contains(fish.Id)) continue; // Defeated fish do not spawn

            if (fish.FishingPrefab != null)
            {
                Instantiate(fish.FishingPrefab, spawnPos, Quaternion.identity);
            }
        }
    }

    public void SetOponent(FishData fishCaught)
    {
        Debug.Log($"{fishCaught.Name} caught");

        // Freeze time when catching a fish so everything pauses while the scene transitions
        Time.timeScale = 0f;

        if (Dog.IsWoke)
        {
            Debug.Log("Mauro is awake! Caught by dog!");
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(Scenes.GameOver);
            }
            else
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(Scenes.GameOver.ToString());
            }
            return;
        }

        _currentOpponent = fishCaught;

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(Scenes.Battle);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(Scenes.Battle.ToString());
        }
    }

    public void MarkFishDefeated(FishData fish)
    {
        if (fish != null && !_defeatedFishIds.Contains(fish.Id))
        {
            _defeatedFishIds.Add(fish.Id);
            Debug.Log($"Fish defeated and registered: {fish.Name} (ID: {fish.Id}). Total defeated: {_defeatedFishIds.Count}");

            if (AreAllFishesDefeated())
            {
                ClearSavedGame();
            }
            else
            {
                SaveGame();
            }
        }
    }

    public bool IsFishDefeated(int fishId)
    {
        return _defeatedFishIds.Contains(fishId);
    }

    public bool AreAllFishesDefeated()
    {
        if (_availableFishes == null || _availableFishes.Count == 0) return false;
        return _defeatedFishIds.Count >= _availableFishes.Count;
    }

    public void LearnSpecialSkill(SkillData skill)
    {
        _playerSpecialSkill = skill;
        Debug.Log($"Player learned special skill: {(skill != null ? skill.SkillName : "None")}");

        if (!AreAllFishesDefeated())
        {
            SaveGame();
        }
    }

    public void ResetGame()
    {
        _defeatedFishIds.Clear();
        _currentOpponent = null;
        _playerSpecialSkill = null;
        Debug.Log("GameManager state reset for new game session.");
    }

    public bool HasSavedGame()
    {
        return PlayerPrefs.GetInt(PrefsKeyHasSavedGame, 0) == 1;
    }

    public void SaveGame()
    {
        if (AreAllFishesDefeated())
        {
            ClearSavedGame();
            return;
        }

        PlayerPrefs.SetInt(PrefsKeyHasSavedGame, 1);

        string defeatedIdsString = string.Join(",", _defeatedFishIds);
        PlayerPrefs.SetString(PrefsKeyDefeatedFishIds, defeatedIdsString);

        string specialSkillName = _playerSpecialSkill != null ? _playerSpecialSkill.name : string.Empty;
        PlayerPrefs.SetString(PrefsKeySpecialSkill, specialSkillName);

        PlayerPrefs.Save();
        Debug.Log($"Game saved with PlayerPrefs. Defeated IDs: [{defeatedIdsString}], Special: '{specialSkillName}'");
    }

    public void LoadGame()
    {
        if (!HasSavedGame())
        {
            return;
        }

        _defeatedFishIds.Clear();
        string defeatedIdsString = PlayerPrefs.GetString(PrefsKeyDefeatedFishIds, string.Empty);
        if (!string.IsNullOrEmpty(defeatedIdsString))
        {
            string[] idTokens = defeatedIdsString.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string token in idTokens)
            {
                if (int.TryParse(token.Trim(), out int fishId))
                {
                    _defeatedFishIds.Add(fishId);
                }
            }
        }

        string specialSkillName = PlayerPrefs.GetString(PrefsKeySpecialSkill, string.Empty);
        if (!string.IsNullOrEmpty(specialSkillName))
        {
            _playerSpecialSkill = LoadSpecialSkillByName(specialSkillName);
        }
        else
        {
            _playerSpecialSkill = null;
        }

        if (AreAllFishesDefeated())
        {
            ClearSavedGame();
            ResetGame();
            return;
        }

        Debug.Log($"Game loaded from PlayerPrefs. Defeated count: {_defeatedFishIds.Count}, Special: {(_playerSpecialSkill != null ? _playerSpecialSkill.SkillName : "None")}");
    }

    public void ClearSavedGame()
    {
        PlayerPrefs.DeleteKey(PrefsKeyHasSavedGame);
        PlayerPrefs.DeleteKey(PrefsKeyDefeatedFishIds);
        PlayerPrefs.DeleteKey(PrefsKeySpecialSkill);
        PlayerPrefs.Save();
        Debug.Log("Saved game cleared from PlayerPrefs.");
    }

    private SkillData LoadSpecialSkillByName(string skillIdentifier)
    {
        if (string.IsNullOrEmpty(skillIdentifier)) return null;

        // Try direct load by asset name in Resources/Objects/Skills/
        SkillData skill = Resources.Load<SkillData>($"Objects/Skills/{skillIdentifier}");
        if (skill != null) return skill;

        // Try finding by matching asset name or SkillName across all skills in Resources
        SkillData[] allSkills = Resources.LoadAll<SkillData>("Objects/Skills");
        if (allSkills != null)
        {
            foreach (SkillData s in allSkills)
            {
                if (s == null) continue;
                if (s.name.Equals(skillIdentifier, StringComparison.OrdinalIgnoreCase) ||
                    s.SkillName.Equals(skillIdentifier, StringComparison.OrdinalIgnoreCase))
                {
                    return s;
                }
            }
        }

        // Try checking skills attached to available fishes
        if (_availableFishes != null)
        {
            foreach (FishData fish in _availableFishes)
            {
                if (fish != null && fish.SpecialSkill != null)
                {
                    if (fish.SpecialSkill.name.Equals(skillIdentifier, StringComparison.OrdinalIgnoreCase) ||
                        fish.SpecialSkill.SkillName.Equals(skillIdentifier, StringComparison.OrdinalIgnoreCase))
                    {
                        return fish.SpecialSkill;
                    }
                }
            }
        }

        return null;
    }
}
