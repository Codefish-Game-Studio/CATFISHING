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

    [SerializeField] private GameObject _transition;
    private Animator _animator;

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
        _animator = _transition.GetComponent<Animator>();
    }

    public void LoadScene(Scenes scene, float delay = 1f)
    {
        StartCoroutine(PlayTransition(scene, delay));
    }

    IEnumerator PlayTransition(Scenes scene, float delay)
    {
        _animator.SetTrigger("Start");

        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene(scene.ToString());
    }
}
