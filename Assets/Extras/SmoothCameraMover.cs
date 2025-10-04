using UnityEngine;

public class SmoothCameraMover : MonoBehaviour
{
    [Header("Target Transform Settings")]
    public Vector3 targetPosition; // The new position to move to
    public Vector3 targetRotation; // The new rotation to rotate to (in Euler angles)

    [Header("Movement and Rotation Speed")]
    public float movementSpeed = 1f; // Speed of movement
    public float rotationSpeed = 1f; // Speed of rotation

    private bool shouldMove = false; // Controls when movement starts

        public void StartCameraMovement()
        {
            shouldMove = true;
        }


    void Update()
    {

        // Perform movement and rotation if triggered
        if (shouldMove)
        {
            // Move smoothly to the target position
            transform.position = Vector3.Lerp(transform.position, targetPosition, movementSpeed * Time.deltaTime);

            // Rotate smoothly to the target rotation
            Quaternion targetQuaternion = Quaternion.Euler(targetRotation); // Convert Euler angles to Quaternion
            transform.rotation = Quaternion.Lerp(transform.rotation, targetQuaternion, rotationSpeed * Time.deltaTime);

            // Stop moving/rotating when close enough to the target
            if (Vector3.Distance(transform.position, targetPosition) < 0.01f && 
                Quaternion.Angle(transform.rotation, targetQuaternion) < 0.1f)
            {
                transform.position = targetPosition;
                transform.rotation = targetQuaternion;
                shouldMove = false; // Stop further movement and rotation
            }
        }
    }
}
