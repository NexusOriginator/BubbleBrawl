using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health_Bubble_Behaviour : MonoBehaviour
{
    public GameObject duckA;
    public GameObject duckB;
    public DuckAController duckAController;
    public DuckBController duckBController;
    public float healthHeal;
    public AudioManager audioManager;
    public HealthOneUIManager healthOne;
    public HealthTwoUIManager healthTwo;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == duckA)
        {
            audioManager.PlayCuePickUPHealthBubble();
            healthOne.IncrementStack();
            if (duckAController.health >= 80)
            {
                duckAController.health = 100;
                Destroy(gameObject);
            }
            else
            {
                duckAController.health += healthHeal;
                Destroy(gameObject);
            }
            
        }

        if (other.gameObject == duckB)
        {
            healthTwo.IncrementStack();
            audioManager.PlayCuePickUPHealthBubble();
            if (duckBController.health >= 80)
            {
                duckBController.health = 100;
                Destroy(gameObject);
            }
            else
            {
                duckBController.health += healthHeal;
                Destroy(gameObject);
            }
            
        }
    }
}
