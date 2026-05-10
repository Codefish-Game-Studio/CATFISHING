using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Scenes
{
    MainMenu,
    Intro,
    Fishing,
    Battle,
    GameOver,
    Ending
}

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    public Animator transitionAnimator;
    public float transitionDelay = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void CallScene(Scenes scene)
    {
        StartCoroutine(LoadScene(scene));
    }

    IEnumerator LoadScene(Scenes scene)
    {
        transitionAnimator.SetTrigger("Start");

        yield return new WaitForSeconds(transitionDelay);

        SceneManager.LoadScene(scene.ToString());
    }
}
