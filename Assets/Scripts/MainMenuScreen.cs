using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainMenuScreen : MonoBehaviour
{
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

    public void OnMouseOver(GameObject button)
    {
        button.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    }

    public void OnMouseExit(GameObject button)
    {
        button.transform.localScale = new Vector3(1, 1, 1);
    }
}
