using UnityEngine;
using UnityEngine.SceneManagement;

public static class CursorHandler
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        UpdateCursorForScene(SceneManager.GetActiveScene().name);
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateCursorForScene(scene.name);
    }

    public static void UpdateCursorForScene(string sceneName)
    {
        string normalized = sceneName?.Replace(" ", "");

        if (normalized == Scenes.Aquarium.ToString() ||
            normalized == "Fishing" ||
            normalized == Scenes.Intro.ToString() ||
            normalized == Scenes.GameOver.ToString() ||
            normalized == Scenes.Ending.ToString())
        {
            Show(false);
        }
        else if (normalized == Scenes.MainMenu.ToString() ||
                 normalized == Scenes.Battle.ToString())
        {
            Show(true);
        }
    }

    public static void Show(bool show)
    {
        UnityEngine.Cursor.visible = show;
        UnityEngine.Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Confined;
    }
}
