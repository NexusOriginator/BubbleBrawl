using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileB : MonoBehaviour
{
    public float moveSpeed = 5f;  // Speed at which the object moves forward
    public GameObject duckA;  // The name of the GameObject you want to detect
    public float damage;
    public DuckAController duckContrA;
    public DuckAbilityA duckAbilityA;
    public AudioManager audioManager;
    public HealthOneUIManager healthOne;

    void Update()
    {
        // Move the object forward
        transform.Translate(-Vector3.up * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the GameObject entering the trigger has the specific name
        if (other.gameObject == duckA && !duckAbilityA.isInvincible)
        {
            healthOne.DecrementStack();
            duckContrA.health -= damage;
            audioManager.PlayCueHurtDuck();
            Destroy(gameObject);
        }
    }
}
