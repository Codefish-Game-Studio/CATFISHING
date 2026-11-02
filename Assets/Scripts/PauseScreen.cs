using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseScreen : MonoBehaviour
{
    private static PauseScreen _instance;
    public static PauseScreen Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<PauseScreen>(true);
            }
            return _instance;
        }
    }

    public bool IsOpen => gameObject.activeSelf;

    [SerializeField] private GameObject _optionsPanel;

    void Awake()
    {
        _instance = this;
    }

    void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    void OnEnable()
    {
        Time.timeScale = 0f;
        CursorHandler.Show(true);
    }

    void OnDisable()
    {
        Time.timeScale = 1f;
        CursorHandler.Show(false);
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (_optionsPanel != null)
        {
            _optionsPanel.SetActive(false);
        }
        gameObject.SetActive(false);
    }

    public void Toggle()
    {
        if (gameObject.activeSelf)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    public void OnOptionsButton()
    {
        if (_optionsPanel != null)
        {
            _optionsPanel.SetActive(true);
        }
    }

    public void OnOptionsButton(GameObject optionsPanel)
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
        }
        else if (_optionsPanel != null)
        {
            _optionsPanel.SetActive(true);
        }
    }

    public void OnMenuButton()
    {
        Time.timeScale = 1f;

        if (GameManager.Instance != null && !GameManager.Instance.AreAllFishesDefeated())
        {
            GameManager.Instance.SaveGame();
        }

        SceneLoader.Instance.LoadScene(Scenes.MainMenu);
    }
}
