using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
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

        if (_playerData == null)
        {
            _playerData = Resources.Load<PlayerData>("Objects/Player/PlayerData");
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
        if (SceneManager.GetActiveScene().name == Scenes.Fishing.ToString())
        {
            SpawnUndefeatedFishes();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == Scenes.MainMenu.ToString())
        {
            ResetGame();
        }
        else if (scene.name == Scenes.Fishing.ToString())
        {
            _currentOpponent = null;

            // Re-find spawn point in the newly loaded Fishing scene
            GameObject spawnObj = GameObject.Find("FishSpawnPoint");
            if (spawnObj != null)
            {
                _fishSpawnPoint = spawnObj.transform;
            }

            SpawnUndefeatedFishes();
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

        if (Dog.IsWoke)
        {
            Debug.Log("Mauro is awake! Caught by dog!");
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadScene(Scenes.GameOver);
            }
            else
            {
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
            SceneManager.LoadScene(Scenes.Battle.ToString());
        }
    }

    public void MarkFishDefeated(FishData fish)
    {
        if (fish != null && !_defeatedFishIds.Contains(fish.Id))
        {
            _defeatedFishIds.Add(fish.Id);
            Debug.Log($"Fish defeated and registered: {fish.Name} (ID: {fish.Id}). Total defeated: {_defeatedFishIds.Count}");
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
    }

    public void ResetGame()
    {
        _defeatedFishIds.Clear();
        _currentOpponent = null;
        _playerSpecialSkill = null;
        Debug.Log("GameManager state reset for new game session.");
    }
}
