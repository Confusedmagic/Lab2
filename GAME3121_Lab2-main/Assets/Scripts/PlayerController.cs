using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;
    public float speed = 5.0f;
    private int count;
    public TextMeshProUGUI countText;
    public GameObject winText;

    [Header("Audio")]
    public AudioClip wallSound;   // boundary wall hit
    public AudioClip winSound;    // played once on win
    public AudioClip deathSound;  // played when destroyed by enemy
    public AudioClip pickupSound;
    private bool hasWon = false;
    private bool isDead = false;

    [Header("Visual Effects")]
    public ParticleSystem deathVFXPrefab;
    public ParticleSystem pickupVFXPrefab;
    public ParticleSystem winVFXPrefab;
    public ParticleSystem playerTrailVFX;

    [Header("Trail Settings")]
    public float trailMinSpeed = 0.15f;
    public float trailBackOffset = 0.45f;
    public float trailHeightOffset = -0.35f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        count = 0;
        rb = GetComponent<Rigidbody>();
        SetCountText();
        winText.gameObject.SetActive(false);

        // Leave already-emitted dust in world space as the ball rolls.
        if (playerTrailVFX != null)
        {
            var main = playerTrailVFX.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            playerTrailVFX.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
    void OnMove(InputValue value)
    {
        Vector2 inputVector = value.Get<Vector2>();
        movementX = inputVector.x;
        movementY = inputVector.y;
    }
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 movementVector = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movementVector * speed);
    }

    // Update after movement so the emitter does not inherit the ball's rolling rotation.
    void LateUpdate()
    {
        if (playerTrailVFX == null || rb == null || isDead)
            return;

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        if (velocity.sqrMagnitude > trailMinSpeed * trailMinSpeed)
        {
            Vector3 direction = velocity.normalized;

            // Position the dust behind the ball and aim it away from movement.
            playerTrailVFX.transform.SetPositionAndRotation(
                transform.position - direction * trailBackOffset + Vector3.up * trailHeightOffset,
                Quaternion.LookRotation(-direction, Vector3.up)
            );

            if (!playerTrailVFX.isEmitting)
                playerTrailVFX.Play(true);
        }
        else if (playerTrailVFX.isEmitting)
        {
            // Stop new dust but let the existing particles fade naturally.
            playerTrailVFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }

    private void OnDisable()
    {
        if (playerTrailVFX != null)
            playerTrailVFX.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDead && other.gameObject.CompareTag("PickUp"))
        {
            // Play pickup sound
            PlaySound(pickupSound);

            // Spawn sparkles at the token before hiding it.
            SpawnVFX(pickupVFXPrefab, other.transform.position);

            // Collect pickup
            other.gameObject.SetActive(false);

            count++;
            SetCountText();
        }
    }

    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();
        if (count >= 12 && !hasWon)
        {
            hasWon = true;
            winText.gameObject.SetActive(true);
            PlaySound(winSound);

            // Celebrate once when the existing 12-token win condition is reached.
            SpawnVFX(winVFXPrefab, transform.position + Vector3.up * 0.5f);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            PlaySound(wallSound);
        }
        if (!isDead && collision.gameObject.CompareTag("Enemy"))
        {
            // Play through SoundManager (not on the Player) so the sound survives Destroy.
            isDead = true;
            PlaySound(deathSound);

            // Spawn independently so the explosion survives the player being destroyed.
            SpawnVFX(deathVFXPrefab, transform.position);
            Destroy(gameObject);
            winText.gameObject.SetActive(true);
            winText.GetComponent<TextMeshProUGUI>().text = "You Lose!";
        }
    }
    // All one-shot effects are independent of the player or pickup.
    void SpawnVFX(ParticleSystem prefab, Vector3 position)
    {
        if (prefab == null)
            return;

        ParticleSystem effect = Instantiate(prefab, position, Quaternion.identity);
        var main = effect.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;
        effect.Play(true);
    }

    void PlaySound(AudioClip clip)
    {
        if (SoundManager.Instance != null) SoundManager.Instance.Play(clip);
    }
}
