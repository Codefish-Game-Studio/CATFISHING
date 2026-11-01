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
    private bool _isTransitioning;

    void Awake()
    {
        Instance = this;
        if (_transition != null)
        {
            _animator = _transition.GetComponent<Animator>();
        }
    }

    void Start()
    {
        if (_animator == null && _transition != null)
        {
            _animator = _transition.GetComponent<Animator>();
        }
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void LoadScene(Scenes scene, float delay = 1f)
    {
        if (_isTransitioning) return;
        _isTransitioning = true;
        StartCoroutine(PlayTransition(scene, delay));
    }

    IEnumerator PlayTransition(Scenes scene, float delay)
    {
        if (_animator != null)
        {
            _animator.SetTrigger("Start");
        }

        yield return new WaitForSecondsRealtime(delay);

        SceneManager.LoadScene(scene.ToString());
    }
}
