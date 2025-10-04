using System.Collections; // Required for IEnumerator
using UnityEngine.UI; // Required for working with UI elements
using UnityEngine;

public class DuckAbilityA : MonoBehaviour
{
    public float currentCapacity;
    public float maxCapacity;
    public float shieldDuration;
    public bool isInvincible = false;
    public GameObject DuckProjectileA;
    public GameObject DuckShieldA;
    public AudioManager audioManager;
    public Slider slider;

    void Start()
    {
        slider.value = currentCapacity;
        slider.maxValue = maxCapacity;
        currentCapacity = 0f;
        DuckShieldA.SetActive(false);
    }

    void Update()
    {
        slider.value = currentCapacity;
        if (currentCapacity == maxCapacity)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                UseAbilityA();
            }

            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                UseShieldA();
            }
        }
    }

    public void IncrementCapacity()
    {
        currentCapacity += 1f;
    }

    private void UseAbilityA()
    {
        audioManager.PlayCueBubbleShoot();
        currentCapacity = 0;
        UnityEngine.Debug.Log("Here!!!");
        GameObject newObject = Instantiate(DuckProjectileA, transform.position, transform.rotation);
    }

    private void UseShieldA()
    {
        currentCapacity = 0;
        StartCoroutine(ActivateDuckShield());
    }

    private IEnumerator ActivateDuckShield()
    {
        DuckShieldA.SetActive(true);
        isInvincible = true;

        yield return new WaitForSeconds(shieldDuration);
        DuckShieldA.SetActive(false);
        isInvincible = false;
    }
}