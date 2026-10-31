using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<FishData> _availableFishes;
    [SerializeField] private Transform _fishSpawnPoint;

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
        foreach (var fish in _availableFishes)
        {
            Instantiate(fish.MiniPrefab, _fishSpawnPoint.position, Quaternion.identity);
        }
    }

    public void SetOponent(FishData fishCaught)
    {
        Debug.Log($"{fishCaught.Name} caught");
    }
}
