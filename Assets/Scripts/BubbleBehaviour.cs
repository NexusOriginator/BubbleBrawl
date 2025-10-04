using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BubbleBehaviour : MonoBehaviour
{
    public GameObject duckA;
    public GameObject duckB;
    public DuckAbilityA duckAbilityA;
    public DuckAbilityB duckAbilityB;
    public AudioManager audioManager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == duckA)
        {
            audioManager.PlayCueBubblePop();
            Destroy(gameObject);
            if (!(duckAbilityA.currentCapacity == duckAbilityA.maxCapacity))
            {
                duckAbilityA.IncrementCapacity();
            }
        }

        if (other.gameObject == duckB)
        {
            audioManager.PlayCueBubblePop();
            Destroy(gameObject);
            if (!(duckAbilityB.currentCapacity == duckAbilityB.maxCapacity))
            {
                duckAbilityB.IncrementCapacity();
            }
        }
    }
}
