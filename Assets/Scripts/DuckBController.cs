using UnityEngine;

public class DuckBController : MonoBehaviour
{
    // Speed for normal forward and backward movement
    public float moveSpeed = 5f;

    // Speed for forward/backward movement while turning
    public float turnMoveSpeed = 3f;

    // Speed for rotation (turning with A or D)
    public float rotationSpeed = 100f;

    // Bool to control if turning requires movement
    public bool requireMovementToTurn = true;

    public float health;

    // Boolean to track if controls are swapped
    private bool areControlsSwapped = false;

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            Destroy(gameObject);
        }

        // Initialize movement and rotation inputs
        float moveInput = 0f; // Forward/Backward movement
        float rotationInput = 0f; // Left/Right rotation
        float currentMoveSpeed = moveSpeed; // Current movement speed

        // Detect movement inputs (W for forward, S for backward)
        if (Input.GetKey(KeyCode.UpArrow))
        {
            moveInput = 1f;
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            moveInput = -1f;
            areControlsSwapped = true; // Swap controls when moving backward
        }
        else
        {
            areControlsSwapped = false; // Reset controls to normal when not moving backward
        }

        // Detect rotation inputs (A for left, D for right)
        if (areControlsSwapped)
        {
            // Swap A and D inputs
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                rotationInput = 1f; // Swapped: Left becomes right
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                rotationInput = -1f; // Swapped: Right becomes left
            }
        }
        else
        {
            // Normal controls
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                rotationInput = -1f; // Normal: Left is left
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                rotationInput = 1f; // Normal: Right is right
            }
        }

        // Adjust movement speed if turning while moving
        if (rotationInput != 0 && moveInput != 0)
        {
            currentMoveSpeed = turnMoveSpeed; // Use reduced speed for turning
        }

        // Move the boat forward or backward
        if (moveInput != 0)
        {
            Vector3 moveDirection = -transform.up * moveInput * currentMoveSpeed * Time.deltaTime;
            transform.Translate(moveDirection, Space.World);
        }

        // Rotate the boat left or right
        if (rotationInput != 0)
        {
            if (!requireMovementToTurn || moveInput != 0)
            {
                float rotationAngle = rotationInput * rotationSpeed * Time.deltaTime;
                transform.Rotate(Vector3.forward, rotationAngle);
            }
        }
    }
}
