using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileA : MonoBehaviour
{
    public float moveSpeed = 5f;  // Speed at which the object moves forward
    public GameObject duckB;  // The name of the GameObject you want to detect
    public float damage;
    public DuckBController duckContrB;
    public DuckAbilityB duckAbilityB;
    public AudioManager audioManager;
    public HealthTwoUIManager healthTwo;

    void Update()
    {
        // Move the object forward
        transform.Translate(-Vector3.up * moveSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the GameObject entering the trigger has the specific name
        if (other.gameObject == duckB && !duckAbilityB.isInvincible)
        {
            healthTwo.DecrementStack();
            duckContrB.health -= damage;
            audioManager.PlayCueHurtDuck();
            Destroy(gameObject);
        }
    }
}
