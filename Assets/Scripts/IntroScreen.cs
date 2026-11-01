using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class IntroScreen : MonoBehaviour
{
    private bool _introSkipped = false;

    void Start()
    {
        CursorHandler.Show(false);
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
        SceneLoader.Instance.LoadScene(Scenes.Fishing);
    }
}
