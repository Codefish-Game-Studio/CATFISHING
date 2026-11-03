using UnityEngine;
using UnityEngine.UI;

public class ButtonHandler : MonoBehaviour
{
    private Button _button;

    void Awake()
    {
        _button = GetComponent<Button>();
    }

    public void OnMouseEnter()
    {
        if (_button.interactable)
        {
            transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
        }
    }

    public void OnMouseExit()
    {
        transform.localScale = new Vector3(1, 1, 1);
    }
}
