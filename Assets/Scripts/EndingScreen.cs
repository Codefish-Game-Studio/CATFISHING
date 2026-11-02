using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingScreen : MonoBehaviour
{
    [SerializeField] private float _delay = 3f;

    void Awake()
    {
        CursorHandler.Show(false);
    }

    void OnEnable()
    {
        CursorHandler.Show(false);
    }

    void Start()
    {
        CursorHandler.Show(false);
        StartCoroutine(Proceed(_delay));
    }

    private IEnumerator Proceed(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadScene(Scenes.MainMenu);
        }
        else
        {
            SceneManager.LoadScene(Scenes.MainMenu.ToString());
        }
    }
}
