using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private float _delay = 3f;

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
            SceneLoader.Instance.LoadScene(Scenes.Aquarium);
        }
        else
        {
            SceneManager.LoadScene(Scenes.Aquarium.ToString());
        }
    }
}
