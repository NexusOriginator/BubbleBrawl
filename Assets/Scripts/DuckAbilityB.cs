using System.Collections; // Required for IEnumerator
using UnityEngine.UI; // Required for working with UI elements
using UnityEngine;

public class DuckAbilityB : MonoBehaviour
{
    public float currentCapacity;
    public float maxCapacity;
    public float shieldDuration;
    public bool isInvincible = false;
    public GameObject DuckProjectileB;
    public GameObject DuckShieldB;
    public AudioManager audioManager;
    public Slider slider;

    void Start()
    {
        slider.value = currentCapacity;
        slider.maxValue = maxCapacity;
        currentCapacity = 0;
        DuckShieldB.SetActive(false);
    }

    void Update()
    {
        slider.value = currentCapacity;
        if (currentCapacity == maxCapacity)
        {
            if (Input.GetKey(KeyCode.RightShift))
            {
                UseAbilityB();
            }

            if (Input.GetKeyDown(KeyCode.RightControl))
            {
                UseShieldB();
            }
        }
    }

    public void IncrementCapacity()
    {
        currentCapacity += 1;
    }

    private void UseAbilityB()
    {
        audioManager.PlayCueBubbleShoot();
        currentCapacity = 0;
        GameObject newObject = Instantiate(DuckProjectileB, transform.position, transform.rotation);
    }

    private void UseShieldB()
    {
        currentCapacity = 0;
        StartCoroutine(ActivateDuckShield());
    }

    private IEnumerator ActivateDuckShield()
    {
        DuckShieldB.SetActive(true);
        isInvincible = true;

        yield return new WaitForSeconds(shieldDuration);
        DuckShieldB.SetActive(false);
        isInvincible = false;
    }
}