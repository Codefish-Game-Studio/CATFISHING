using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScreen : MonoBehaviour
{
    private const string PrefsKeyIntroPlayed = "Catfishing_IntroPlayed";

    void Start()
    {
        CursorHandler.Show(true);
    }

    public void OnPlayButton()
    {
        bool hasPlayedIntro = PlayerPrefs.GetInt(PrefsKeyIntroPlayed, 0) == 1;
        Scenes targetScene = hasPlayedIntro ? Scenes.Aquarium : Scenes.Intro;

        if (!hasPlayedIntro)
        {
            PlayerPrefs.SetInt(PrefsKeyIntroPlayed, 1);
            PlayerPrefs.Save();
        }

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(targetScene);
        }
        else
        {
            SceneManager.LoadScene(targetScene.ToString());
        }
    }

    public void OnCreditsButton(GameObject creditsPanel)
    {
        creditsPanel.SetActive(true);
    }

    public void OnOptionsButton(GameObject optionsPanel)
    {
        optionsPanel.SetActive(true);
    }

    public void OnQuitButton()
    {
        if (GameManager.Instance != null && !GameManager.Instance.AreAllFishesDefeated())
        {
            GameManager.Instance.SaveGame();
        }

        Application.Quit();
    }
}
