using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameEventListener : MonoBehaviour
{
    public GameEvent GameEvent;

    [SerializeField] private UnityEvent _onEventTriggered;

    void OnEnable()
    {
        GameEvent.AddListener(this);
    }

    void OnDisable()
    {
        GameEvent.RemoveListener(this);
    }

    public void OnEventTriggered()
    {
        _onEventTriggered.Invoke();
    }
}
