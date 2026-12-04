using UnityEngine;

public class PlayerModelRotation : MonoBehaviour
{
    // Reference to the original player's Rigidbody
    public Rigidbody playerRB;

    // How quickly the character turns
    public float rotationSpeed = 10f;

    private Quaternion targetRotation;

    void Start()
    {
        targetRotation = transform.rotation;
    }

    void LateUpdate()
    {
        // Get the player's movement direction
        Vector3 direction = playerRB.linearVelocity;

        // Ignore vertical movement
        direction.y = 0f;

        // Only change direction when the player moves
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion desiredRotation =
                Quaternion.LookRotation(direction);

            targetRotation = Quaternion.Slerp(
                targetRotation,
                desiredRotation,
                Time.deltaTime * rotationSpeed
            );
        }

        // Keep the character upright independently
        // of the rolling ball's rotation
        transform.rotation = targetRotation;
    }
}