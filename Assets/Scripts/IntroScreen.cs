using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroScreen : MonoBehaviour
{
    private const string PrefsKeyIntroPlayed = "Catfishing_IntroPlayed";
    private bool _introSkipped = false;

    void Start()
    {
        CursorHandler.Show(false);
        PlayerPrefs.SetInt(PrefsKeyIntroPlayed, 1);
        PlayerPrefs.Save();
    }

    void Update()
    {
        if (_introSkipped) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            EndIntro();
            _introSkipped = true;
        }
    }

    private void EndIntro()
    {
        PlayerPrefs.SetInt(PrefsKeyIntroPlayed, 1);
        PlayerPrefs.Save();

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(Scenes.Aquarium);
        }
        else
        {
            SceneManager.LoadScene(Scenes.Aquarium.ToString());
        }
    }
}
