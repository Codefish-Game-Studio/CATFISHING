using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private List<FishData> avaliableFishes;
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
            Instantiate(_fish.MiniPrefab, fishSpawnPoint.position, Quaternion.identity);
        }
    }

    public void SetOponent(FishData fishCaught)
    {
        Debug.Log($"{fishCaught.Name} caught");
    }
}
