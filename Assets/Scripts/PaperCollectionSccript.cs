using System; 
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Handles collectible page behavior including collection detection,
/// light activation, ammunition rewards, and event triggering.
/// </summary>
public class Collectible : MonoBehaviour
{
    #region Events
    [Tooltip("Static event triggered when any collectible is collected")]
    public static event Action OnCollected;
    #endregion

    #region Audio
    [Tooltip("Audio source for collection sound")]
    public AudioSource source;
    
    [Tooltip("Sound played when page is collected")]
    public AudioClip CollectionSound;
    #endregion

    #region Static Tracking
    [Tooltip("Total number of collectibles in the scene (auto-incremented)")]
    public static int total;
    #endregion

    #region Light System
    [Tooltip("Array of lights to activate when page is collected")]
    public Light[] lightsToTurnOn;
    #endregion

    #region Weapon System
    [Tooltip("Reference to weapon system for ammunition rewards")]
    public LightFade gun;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Increment total collectible count when object is created
    /// </summary>
    void Awake() => total++;

    /// <summary>
    /// Update method (currently empty - placeholder for future functionality)
    /// </summary>
    void Update()
    {
        // :D - Placeholder for future functionality
    }
    #endregion

    #region Collection System
    /// <summary>
    /// Handle player collision with collectible
    /// </summary>
    /// <param name="other">Collider that entered the trigger</param>
    void OnTriggerEnter(Collider other)
    {
        // Check if the collider belongs to the player
        if (other.CompareTag("Player"))
        {
            // Activate associated lights
            ActivateLights();

            // Reward player with ammunition
            if (gun != null)
                gun.MoreBullets(3);

            // Play collection sound
            source.PlayOneShot(CollectionSound);
            
            // Trigger collection event
            OnCollected?.Invoke();
            
            // Remove the collectible from the scene
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Activate lights associated with this collectible
    /// </summary>
    private void ActivateLights()
    {
        foreach (Light light in lightsToTurnOn)
        {
            if (light != null)
            {
                // Try to get flicker component for atmospheric effect
                FlickerLight flicker = light.GetComponent<FlickerLight>();
                if (flicker != null)
                    flicker.StartFlicker(); // Start flickering effect
                else
                    light.enabled = true; // Fallback: just turn on the light
            }
        }
    }
    #endregion
}
