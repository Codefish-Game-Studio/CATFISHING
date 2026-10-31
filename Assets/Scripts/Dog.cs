using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// Mauro must start sleeping and wake up periodically
// If the player catches a fish while Mauro is awake, it causes Game Over
// Sleep and awake durations must be random

public class Dog : MonoBehaviour
{
    public static bool IsWoke;

    void Start()
    {
        IsWoke = false;
        StartCoroutine(Nap());
    }

    IEnumerator Nap()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(4, 14));
            GetComponent<Animator>().SetTrigger("TrocarEstado");
            Debug.Log("playing animation");
            yield return new WaitForSeconds(1f);
            IsWoke = true;
            GetComponent<Animator>().SetTrigger("TrocarEstado");
            Debug.Log("awake = " + IsWoke);
            yield return new WaitForSeconds(Random.Range(2, 6));
            GetComponent<Animator>().SetTrigger("TrocarEstado");
            yield return new WaitForSeconds(0.5f);
            IsWoke = false;
            GetComponent<Animator>().SetTrigger("TrocarEstado");
            Debug.Log("awake = " + IsWoke);
        }
    }
}
