using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using UnityEngine;

public class Fish : MonoBehaviour
{
    public FishData Data;

    public void GetCaught()
    {
        // Debug.Log($"{gameObject.name} was caught");
        GameManager.Instance.SetOponent(Data);
    }
}
