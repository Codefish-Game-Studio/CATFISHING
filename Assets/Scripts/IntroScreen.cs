using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class IntroScreen : MonoBehaviour
{
    private bool introSkipped = false;

    void Update()
    {
        if (introSkipped) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            EndIntro();
            introSkipped = true;
        }
    }

    private void EndIntro()
    {
        SceneLoader.Instance.LoadScene(Scenes.Fishing);
    }
}
