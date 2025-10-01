using UnityEngine;
using System.Collections;

/// <summary>
/// Manages flashlight behavior when running or aiming.
/// Lowers flashlight intensity and angle for realistic movement effects.
/// </summary>
public class RunLowersView : MonoBehaviour
{
    #region Light Settings
    [Header("Light Settings")]
    [Tooltip("Speed of smooth transitions between light states")]
    public float smoothSpeed = 20f;
    
    [Tooltip("Angle to dip the flashlight when running/aiming")]
    public float FlashlightDip = 45f;
    
    [Tooltip("Reduced intensity when running or aiming")]
    public float FlashlightIntensity = .25f;
    
    [Tooltip("Flashlight cone angle (unused in current implementation)")]
    public float FlashlightAngle = 102f;
    
    [Tooltip("Flashlight range (unused in current implementation)")]
    public float FlashlightRange = 10;
    #endregion

    #region Private Variables
    [Tooltip("Original light intensity for normal state")]
    private float LightIntensity;
    
    [Tooltip("Light component reference")]
    private Light myLight;
    
    [Tooltip("Original rotation for normal state")]
    private Quaternion originalRotation;
    
    [Tooltip("Tilted rotation for running/aiming state")]
    private Quaternion tiltedRotation;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize light component and rotation states
    /// </summary>
    void Start()
    {
        // Get light component and store original intensity
        myLight = GetComponent<Light>();
        LightIntensity = myLight.intensity; 

        // Store original rotation and calculate tilted rotation
        originalRotation = transform.localRotation;
        tiltedRotation = originalRotation * Quaternion.Euler(FlashlightDip, 0f, 0f); 
    }

    /// <summary>
    /// Turn off light when component is disabled
    /// Note: Using OnDisable instead of OnEnable due to Unity timing issues
    /// </summary>
    void OnDisable()
    {
        myLight.intensity = 0; 
    }

    /// <summary>
    /// Handle flashlight state transitions based on player input
    /// </summary>
    void Update()
    {
        // Check for running and aiming input
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        bool FlashlightDown = Input.GetMouseButton(1);

        float targetIntensity;
        Quaternion targetRotation;

        // Determine target state based on input
        if (isRunning || FlashlightDown)
        {
            // Use reduced intensity and tilted rotation
            targetIntensity = FlashlightIntensity;
            targetRotation = tiltedRotation;
        }
        else
        {
            // Use normal intensity and rotation
            targetIntensity = LightIntensity; 
            targetRotation = originalRotation;
        }

        // Smoothly transition to target state
        myLight.intensity = Mathf.Lerp(myLight.intensity, targetIntensity, Time.deltaTime * smoothSpeed);
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, Time.deltaTime * smoothSpeed);
    }
    #endregion
}
