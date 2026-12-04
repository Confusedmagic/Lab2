
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public Transform player;

    private NavMeshAgent agent;

    // Reference to the enemy's Animator component
    private Animator animator;

    void Start()
    {
        // Get the NavMeshAgent from the parent object
        agent = GetComponent<NavMeshAgent>();

        // Find the Animator inside EnemyModel
        animator = GetComponentInChildren<Animator>();

        // Enable the enemy's animation
        if (animator != null)
        {
            animator.enabled = true;
        }
    }

    void Update()
    {
        // Continuously follow the player's position
        if (player != null)
        {
            agent.SetDestination(player.position);
        }
    }
}
