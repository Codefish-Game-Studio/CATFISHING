using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuScreen : MonoBehaviour
{
    void Start()
    {
        CursorHandler.Show(true);
    }

    public void Play()
    {
        SceneLoader.Instance.LoadScene(Scenes.Intro);
    }

    public void Credits(GameObject creditsPanel)
    {
        creditsPanel.SetActive(true);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
