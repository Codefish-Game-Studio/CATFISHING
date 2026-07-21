using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<FishTemplate> avaliableFishes;
    [SerializeField] private Transform fishSpawnPoint;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        foreach (var _fish in avaliableFishes)
        {
            Instantiate(_fish.MiniPrefab, fishSpawnPoint);
        }
    }

    public void SetOponent(FishTemplate fishCaught)
    {
        Debug.Log($"{fishCaught.Name} caught");
    }
}
