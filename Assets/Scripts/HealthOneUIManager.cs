using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthOneUIManager : MonoBehaviour
{
    [Header("Health UI Settings")]

    public List<GameObject> stack; // Public list to hold the stack of GameObjects
    public int maxStackSize = 10;  // Maximum number of GameObjects allowed in the stack
    private int currentCount = 5;  // Current number of active objects in the stack
    public GameObject EndScreen;

    public void IncrementStack()
    {
        if (currentCount < maxStackSize && currentCount < stack.Count)
        {
            stack[currentCount].SetActive(true); // Activate the next GameObject in the stack
            currentCount++; // Increment the count
        }
        else
        {
            Debug.LogWarning("Max stack size reached or no more objects in the stack!");
        }
    }

    public void DecrementStack()
    {
        if (currentCount > 0)
        {
            currentCount--; // Decrement the count
            stack[currentCount].SetActive(false); // Deactivate the last active GameObject in the stack
        }
        else
        {
            Debug.LogWarning("Stack is already empty!");
        }
    }

    void Update()
    {
        if (currentCount == 0)
        {
            EndScreen.SetActive(true);
            return;
        }
    }
}
