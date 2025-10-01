using UnityEngine;
using System.Collections;

/// <summary>
/// Creates a flickering light effect for atmospheric lighting.
/// Used to make lights flicker on and off for a specified duration with random intervals.
/// </summary>
public class FlickerLight : MonoBehaviour
{
    #region Light Configuration
    [Tooltip("Light component to flicker (auto-assigned if null)")]
    public Light flickerLight;
    
    [Tooltip("Total duration the flicker effect lasts")]
    public float flickerDuration = 1.5f;
    
    [Tooltip("Minimum time between flicker state changes")]
    public float minInterval = 0.05f;
    
    [Tooltip("Maximum time between flicker state changes")]
    public float maxInterval = 0.2f;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize the flicker light component
    /// </summary>
    void Awake()
    {
        // Auto-assign light component if not set
        if (flickerLight == null)
            flickerLight = GetComponent<Light>();
    }
    #endregion

    #region Flicker Control
    /// <summary>
    /// Start the flicker effect coroutine
    /// </summary>
    public void StartFlicker()
    {
        StartCoroutine(Flicker());
    }

    /// <summary>
    /// Coroutine that handles the flickering effect
    /// </summary>
    /// <returns>IEnumerator for coroutine execution</returns>
    IEnumerator Flicker()
    {
        // Calculate when the flicker should end
        float endTime = Time.time + flickerDuration;
        
        // Continue flickering until duration is reached
        while (Time.time < endTime)
        {
            // Toggle light on/off
            flickerLight.enabled = !flickerLight.enabled;
            
            // Wait for random interval before next toggle
            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));
        }
        
        // Ensure light is on when flicker ends
        flickerLight.enabled = true;
    }
    #endregion
}
