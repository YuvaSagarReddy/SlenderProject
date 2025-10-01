using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// First-person controller for player movement and camera rotation.
/// Handles walking, running, jumping, and mouse look with smooth acceleration.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FPSController : MonoBehaviour
{
    #region Camera Reference
    [Tooltip("Player camera for first-person view")]
    public Camera playerCamera;
    #endregion

    #region Movement Settings
    [Header("Movement Settings")]
    [Tooltip("Walking speed")]
    public float walkSpeed = 6f;
    
    [Tooltip("Running speed (when holding Left Shift)")]
    public float runSpeed = 12f;
    
    [Tooltip("Jump force")]
    public float jumpPower = 7f;
    
    [Tooltip("Gravity strength")]
    public float gravity = 20f;
    
    [Tooltip("Movement acceleration/deceleration")]
    public float acceleration = 10f;
    #endregion

    #region Look Settings
    [Header("Look Settings")]
    [Tooltip("Mouse sensitivity for looking around")]
    public float lookSpeed = 2f;
    
    [Tooltip("Maximum vertical look angle (degrees)")]
    public float lookXLimit = 45f;
    #endregion

    #region Private Variables
    [Tooltip("Character controller component")]
    private CharacterController characterController;
    
    [Tooltip("Current movement direction")]
    private Vector3 moveDirection = Vector3.zero;
    
    [Tooltip("Current velocity (unused in current implementation)")]
    private Vector3 velocity = Vector3.zero;
    
    [Tooltip("Current vertical rotation for camera")]
    private float rotationX = 0;
    
    [Tooltip("Flag to enable/disable movement")]
    private bool canMove = true;

    [Tooltip("Flag for running state (unused in current implementation)")]
    private bool StartRun;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize controller components and cursor state
    /// </summary>
    void Start()
    {
        // Get character controller component
        characterController = GetComponent<CharacterController>();
        
        // Lock cursor to center of screen for FPS controls
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    /// <summary>
    /// Handle movement and rotation input
    /// </summary>
    void Update()
    {
        if (canMove)
        {
            HandleMovement();
            HandleRotation();
        }
    }
    #endregion

    #region Movement System
    /// <summary>
    /// Handle player movement including walking, running, and jumping
    /// </summary>
    void HandleMovement()
    {
        // Get forward and right vectors relative to player rotation
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        // Check if player is running
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        
        // Calculate target speeds based on input and running state
        float targetSpeedX = (isRunning ? runSpeed : walkSpeed) * Input.GetAxisRaw("Horizontal");
        float targetSpeedZ = (isRunning ? runSpeed : walkSpeed) * Input.GetAxisRaw("Vertical");

        // Calculate target velocity vector
        Vector3 targetVelocity = (forward * targetSpeedZ) + (right * targetSpeedX);
        
        // Smoothly interpolate to target velocity
        moveDirection.x = Mathf.Lerp(moveDirection.x, targetVelocity.x, acceleration * Time.deltaTime);
        moveDirection.z = Mathf.Lerp(moveDirection.z, targetVelocity.z, acceleration * Time.deltaTime);

        // Handle gravity and jumping
        if (characterController.isGrounded)
        {
            // Apply small downward force to keep player grounded
            moveDirection.y = -1f;

            // Handle jump input
            if (Input.GetButtonDown("Jump"))
            {
                moveDirection.y = jumpPower;
            }
        }
        else
        {
            // Apply gravity when not grounded
            moveDirection.y -= gravity * Time.deltaTime;
        }

        // Apply movement
        characterController.Move(moveDirection * Time.deltaTime);
    }
    #endregion

    #region Camera System
    /// <summary>
    /// Handle mouse look for camera rotation
    /// </summary>
    void HandleRotation()
    {
        // Handle vertical mouse movement (pitch)
        rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        
        // Apply vertical rotation to camera
        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        
        // Handle horizontal mouse movement (yaw) - rotate entire player
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
    }
    #endregion
}
