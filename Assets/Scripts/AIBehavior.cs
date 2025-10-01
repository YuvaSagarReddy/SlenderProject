
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// AI Behavior script for the Slender Man enemy character.
/// Handles patrol, chase, and attack states with dynamic sight range adjustment.
/// Features teleportation when shot and audio feedback for different states.
/// </summary>
public class AIBehavior : MonoBehaviour
{
    #region Audio Configuration
    [Header("Audio")]
    [Tooltip("Audio source component for playing enemy sounds")]
    public AudioSource source;
    
    [Tooltip("Sound played when enemy is chasing the player")]
    public AudioClip ChaseSound;
    
    [Tooltip("Sound played when enemy takes damage")]
    public AudioClip HurtSound;
    
    [Tooltip("Sound played when enemy kills the player")]
    public AudioClip WhenHeKillsYOU;
    
    [Tooltip("Flag to control chase sound playback")]
    public bool PlayChaseSound = false;
    
    // Dynamic sight range system variables
    private float sightRangeTarget;  // Target sight range for smooth transitions
    private float sightRangeSpeed = 5f;  // Speed of sight range transitions
    #endregion

    #region Teleportation Settings
    [Header("When Shot")]
    [Tooltip("Maximum distance the enemy can teleport when shot")]
    public float teleportDistance;
    #endregion

    #region NavMesh Configuration
    [Header("NavMesh AI Info")]
    [Tooltip("NavMesh agent component for pathfinding")]
    public NavMeshAgent agent;
    
    [Tooltip("Reference to the player's transform")]
    public Transform player;
    
    [Tooltip("Layer mask for ground detection")]
    public LayerMask whatIsGround;
    
    [Tooltip("Layer mask for player detection")]
    public LayerMask whatIsPlayer;
    #endregion

    #region Patrol System
    [Header("AI Data")]
    [Tooltip("Current walk point for patrol behavior")]
    public Vector3 walkPoint;
    
    [Tooltip("Flag indicating if a walk point has been set")]
    bool walkPointSet;
    
    [Tooltip("Range for generating random walk points")]
    public float walkPointRange;
    #endregion

    #region State Management
    [Header("States")]
    [Tooltip("Current sight range for player detection")]
    public float sightRange;
    
    [Tooltip("Attack range for triggering attack state")]
    public float attackRange;
    
    [Tooltip("Flag indicating if player is within sight range")]
    public bool playerInSightRange;
    
    [Tooltip("Flag indicating if player is within attack range")]
    public bool playerInAttackRange;
    
    [Tooltip("Base sight range value for dynamic adjustments")]
    private float sightRangeValue;
    #endregion

    #region UI Reference
    [Tooltip("Reference to canvas controller for UI management")]
    public CanvasController canvasController;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize AI behavior components and references
    /// </summary>
    private void Awake()
    {
        // Store the initial sight range value for dynamic adjustments
        sightRangeValue = sightRange;
        sightRangeTarget = sightRangeValue;
        
        // Find and store reference to the player
        player = GameObject.Find("Player").transform;
        
        // Get the NavMesh agent component
        agent = GetComponent<NavMeshAgent>();
    }

    /// <summary>
    /// Main update loop handling AI state machine and dynamic sight range
    /// </summary>
    private void Update()
    {
        // Define sight range limits for dynamic adjustment
        float minSight = sightRangeValue - 5f;
        float maxSight = sightRangeValue + 10000f;

        // Handle dynamic sight range adjustment based on player input
        HandleDynamicSightRange(minSight, maxSight);

        // Smoothly interpolate to the target sight range
        sightRange = Mathf.Lerp(sightRange, sightRangeTarget, Time.deltaTime * sightRangeSpeed);

        // Execute AI state machine
        ExecuteAIStateMachine();
    }
    #endregion

    #region Dynamic Sight Range System
    /// <summary>
    /// Handles dynamic sight range adjustment based on player actions
    /// </summary>
    /// <param name="minSight">Minimum sight range value</param>
    /// <param name="maxSight">Maximum sight range value</param>
    private void HandleDynamicSightRange(float minSight, float maxSight)
    {
        // Increase sight range when player is running (Left Shift)
        if (Input.GetKey(KeyCode.LeftShift))
        {
            sightRangeTarget += 0.1f;
            sightRangeTarget = Mathf.Clamp(sightRangeTarget, minSight, maxSight);
        }
        // Decrease sight range when player is aiming (Right Mouse Button)
        else if (Input.GetMouseButton(1))
        {
            sightRangeTarget -= 0.2f;
            sightRangeTarget = Mathf.Clamp(sightRangeTarget, minSight, maxSight);
        }
        else
        {
            // Gradually return to base sight range when no input
            if (sightRangeTarget < sightRangeValue)
            {
                sightRangeTarget += 0.1f;
                if (sightRangeTarget > sightRangeValue) sightRangeTarget = sightRangeValue;
            }
            else if (sightRangeTarget > sightRangeValue)
            {
                sightRangeTarget -= 0.1f;
                if (sightRangeTarget < sightRangeValue) sightRangeTarget = sightRangeValue;
            }
        }
    }
    #endregion

    #region AI State Machine
    /// <summary>
    /// Executes the main AI state machine logic
    /// </summary>
    private void ExecuteAIStateMachine()
    {
        // Check if player is within sight range
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);
        
        // Check if player is within attack range
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);

        // State machine logic
        if (!playerInSightRange && !playerInAttackRange)
        {
            // Player is nowhere to be found - patrol
            Patroling();
        }
        else if (playerInSightRange && !playerInAttackRange)
        {
            // Player is in sight range but not attack range - chase
            ChasePlayer();
        }
        else if (playerInAttackRange && playerInSightRange)
        {
            // Player is in both sight and attack range - attack
            AttackPlayer();
        }
    }
    #endregion

    #region AI Behaviors
    /// <summary>
    /// Patrol behavior - enemy moves randomly around the area
    /// </summary>
    private void Patroling()
    {
        // Set patrol movement parameters
        GetComponent<NavMeshAgent>().speed = 15;
        GetComponent<NavMeshAgent>().acceleration = 200;

        // Stop chase sound and prepare for next chase
        source.Stop();
        PlayChaseSound = true;

        // If there is nowhere to walk, find somewhere
        if (!walkPointSet) SearchWalkPoint();

        // If there is somewhere to walk, walk to it
        if (walkPointSet) agent.SetDestination(walkPoint);
        
        // Calculate distance to current walk point
        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        // Check if walk point has been reached
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }

    /// <summary>
    /// Search for a new random walk point within the patrol range
    /// </summary>
    private void SearchWalkPoint()
    {
        // Calculate random point within walk point range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);
        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        // Verify the walk point is on valid ground
        if (Physics.Raycast(walkPoint, -transform.up, 3f, whatIsGround))
            walkPointSet = true;
    }

    /// <summary>
    /// Chase behavior - enemy pursues the player
    /// </summary>
    private void ChasePlayer()
    {
        // Handle chase sound playback
        if (PlayChaseSound && !source.isPlaying)
        {
            source.PlayOneShot(ChaseSound);
            PlayChaseSound = false;
        }
        if (!source.isPlaying)
        {
            PlayChaseSound = true;
        }
        
        // Set chase movement parameters (slower than patrol)
        GetComponent<NavMeshAgent>().speed = 8;
        GetComponent<NavMeshAgent>().acceleration = 12;

        // Set destination to player's current position
        agent.SetDestination(player.position);
    }

    /// <summary>
    /// Attack behavior - enemy attacks the player (triggers game over)
    /// </summary>
    private void AttackPlayer()
    {
        // Trigger game over through canvas controller
        canvasController.OnEnemyAttack();
    }


    #endregion

    #region Damage System
    /// <summary>
    /// Handle damage taken by the enemy (teleportation effect)
    /// </summary>
    /// <param name="damage">Amount of damage (not used, kept for compatibility)</param>
    public void TakeDamage(int damage)
    {
        // Play hurt sound effect
        source.PlayOneShot(HurtSound);

        // Generate a random offset within teleport distance
        Vector3 randomOffset = Random.insideUnitSphere * teleportDistance;
        randomOffset.y = 0; // Keep enemy on ground level

        Vector3 targetPosition = transform.position + randomOffset;

        // Raycast downward to ensure teleportation is on valid ground
        RaycastHit hit;
        if (Physics.Raycast(targetPosition + Vector3.up * 5f, Vector3.down, out hit, 10f, whatIsGround))
        {
            transform.position = hit.point;
        }

        // Reset sight range to prevent immediate re-detection
        sightRange = 0;
    }






    #endregion

    #region Debug Visualization
    /// <summary>
    /// Draw debug gizmos in the Unity editor
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // Draw attack range sphere (red)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // Draw sight range sphere (yellow)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
    #endregion
  
}