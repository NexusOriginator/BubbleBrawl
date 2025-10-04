using UnityEngine;

public class MeshCyclerSinglePlayer : MonoBehaviour
{
    [Header("Meshes to Cycle Through")]
    [SerializeField] private Mesh[] meshArray; // Array of meshes to cycle through

    [Header("Player Object to Sync")]
    [SerializeField] private GameObject player; // The single player object to sync with

    private int currentMeshIndex = 0; // Tracks the current mesh index
    private MeshFilter meshFilter; // Reference to the MeshFilter component on this GameObject

    private void Start()
    {
        // Get the MeshFilter component on this GameObject
        meshFilter = GetComponent<MeshFilter>();

        // Ensure the MeshFilter exists
        if (meshFilter == null)
        {
            Debug.LogError("No MeshFilter found on this GameObject! Please add one.");
            return;
        }

        // Set the initial mesh if the array is not empty
        if (meshArray != null && meshArray.Length > 0)
        {
            meshFilter.mesh = meshArray[currentMeshIndex];
            SyncMeshWithPlayer(); // Sync the initial mesh
        }
    }

    // Call this method to cycle forward through the meshes
    public void CycleForward()
    {
        if (meshArray == null || meshArray.Length == 0)
        {
            Debug.LogWarning("Mesh array is empty! Assign meshes in the Inspector.");
            return;
        }

        // Increment the index and wrap around
        currentMeshIndex = (currentMeshIndex + 1) % meshArray.Length;

        // Apply the new mesh and sync
        UpdateMesh();
        SyncMeshWithPlayer();
    }

    // Call this method to cycle backward through the meshes
    public void CycleBackward()
    {
        if (meshArray == null || meshArray.Length == 0)
        {
            Debug.LogWarning("Mesh array is empty! Assign meshes in the Inspector.");
            return;
        }

        // Decrement the index and wrap around
        currentMeshIndex = (currentMeshIndex - 1 + meshArray.Length) % meshArray.Length;

        // Apply the new mesh and sync
        UpdateMesh();
        SyncMeshWithPlayer();
    }

    // Updates the MeshFilter on this GameObject
    private void UpdateMesh()
    {
        if (meshFilter != null && meshArray[currentMeshIndex] != null)
        {
            meshFilter.mesh = meshArray[currentMeshIndex];
        }
    }

    // Syncs the mesh with the single player object
    private void SyncMeshWithPlayer()
    {
        // Ensure the player object is assigned
        if (player == null)
        {
            Debug.LogWarning("Player object is not assigned in the Inspector.");
            return;
        }

        // Get and update the MeshFilter component on the player
        MeshFilter playerMeshFilter = player.GetComponent<MeshFilter>();

        if (playerMeshFilter != null)
        {
            playerMeshFilter.mesh = meshArray[currentMeshIndex];
        }
        else
        {
            Debug.LogWarning("Player object is missing a MeshFilter component.");
        }
    }
}
