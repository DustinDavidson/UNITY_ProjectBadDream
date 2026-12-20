using UnityEngine;

// Controls the Stalker enemy. Uses a state machine: each behavior (spawning,
// stalking, attacking) lives in its own IStalkerState class, and this class
// just holds shared data and forwards Update to the current state.
public class StalkerAI : MonoBehaviour
{
    // References
    public Player player;
    public FlashLight flashlight;

    // Movement and combat
    public float moveSpeed = 4.5f;
    public float attackRange = 0.75f;   // Distance to the player that triggers the attack

    [Header("Spawn Settings")]
    public float spawnRadius = 10f;         // How far from the player the stalker appears
    public float darknessTimer = 0f;        // Time the player has spent away from light
    public float darknessThreshold = 5f;    // Darkness time needed before a spawn is rolled
    public float cooldownTimer = 0f;        // Counts down after a despawn
    public float cooldownDuration = 10f;    // Time before the stalker can spawn again
    public float spawnChance = 0.25f;       // Chance (0 to 1) of spawning once the threshold is met
    public float lightCheckRadius = 20f;    // How far around the player to look for lights
    public float seenTimer = 0f;            // Time the stalker has been lit by the flashlight
    public float seenThreshold = 1.5f;      // Lit time (scaled by brightness) before it despawns

    private IStalkerState currentState;

    void Start()
    {
        // Begin hidden, waiting for the player to be in the dark
        currentState = new StalkerSpawnState();
        currentState.EnterState(this);
    }

    void Update()
    {
        // All behavior is handled by whichever state is active
        currentState.UpdateState(this);
    }

    // Returns true if a light source near the player has a clear line to them.
    // Lights need a collider and the "Light" tag to be detected.
    public bool NearbyLight()
    {
        // Find every collider within range of the player
        Collider[] colliders = Physics.OverlapSphere(player.transform.position, lightCheckRadius);
        foreach(Collider col in colliders)
        {
            if(col.gameObject.tag == "Light")
            {
                // Cast a ray from the player toward the light to make sure
                // no wall is blocking it
                Vector3 directionToLight = col.transform.position - player.transform.position;
                RaycastHit hit;
                if(Physics.Raycast(player.transform.position, directionToLight, out hit, lightCheckRadius))
                {
                    // The first thing the ray hits must be the light itself
                    if(hit.collider.gameObject.tag == "Light")
                    {
                        return true;
                    }
                }
            }
            
        }
         return false;       
    }

    // Leaves the current state and enters a new one, making sure
    // ExitState and EnterState each get called
    public void SwitchState(IStalkerState newState)
    {
        if (currentState != null)
        {
            currentState.ExitState(this);
        }
        currentState = newState;
        currentState.EnterState(this);
    }

    // Shows or hides the stalker's model (the hitbox is not affected)
    public void IsVisible(bool visible)
    {
        foreach (var renderer in GetComponentsInChildren<MeshRenderer>())
        {
            renderer.enabled = visible;
        }
    }
    
}