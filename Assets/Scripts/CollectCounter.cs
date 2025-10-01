using System;
using UnityEngine;

/// <summary>
/// Manages the collection counter UI display for pages and ammunition.
/// Handles text updates, fade effects, and win condition triggering.
/// </summary>
public class CollectCounter : MonoBehaviour
{
    #region UI Components
    [Tooltip("Text component for displaying collection count")]
    TMPro.TMP_Text text;
    
    [Tooltip("Text component for displaying ammunition count (unused in current implementation)")]
    TMPro.TMP_Text AmmoText;
    #endregion

    #region Collection Tracking
    [Tooltip("Current number of pages collected")]
    int count;
    
    [Tooltip("Current ammunition count (unused in current implementation)")]
    int AmmoCount;
    #endregion

    #region Visual Effects
    [Tooltip("Speed at which text fades out")]
    float fadeSpeed = 0.5f;
    
    [Tooltip("Original color of the text for reset purposes")]
    Color originalColor;
    #endregion

    #region References
    [Tooltip("Reference to canvas controller for UI management")]
    public CanvasController canvasController;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize text component and store original color
    /// </summary>
    void Awake()
    {
        text = GetComponent<TMPro.TMP_Text>();
        originalColor = text.color;
    }

    /// <summary>
    /// Update count display on start
    /// </summary>
    void Start()
    {
        UpdateCount();
    }

    /// <summary>
    /// Subscribe to collectible collection events
    /// </summary>
    void OnEnable() => Collectible.OnCollected += OnCollectibleCollected;
    
    /// <summary>
    /// Unsubscribe from collectible collection events
    /// </summary>
    void OnDisable() => Collectible.OnCollected -= OnCollectibleCollected;
    #endregion

    #region Event Handling
    /// <summary>
    /// Handle collectible collection event
    /// </summary>
    void OnCollectibleCollected()
    {
        count++;
        UpdateCount();
        ResetOpacity();
    }
    #endregion

    #region UI Updates
    /// <summary>
    /// Update the collection count display text
    /// </summary>
    void UpdateCount()
    {
        if (count >= 1)
        {
            // Display current collection progress and ammunition bonus
            text.text = $"Pages collected: {count} / {Collectible.total}\n +3 bullets";

            // Check for win condition
            if (count == Collectible.total)
            {
                canvasController.TriggerWinUI();
            }
        }
    }

    /// <summary>
    /// Gradually fade out the text over time
    /// </summary>
    void Update()
    {
        // Gradually fade text out
        Color color = text.color;
        color.a = Mathf.MoveTowards(color.a, 0f, fadeSpeed * Time.deltaTime);
        text.color = color;
    }

    /// <summary>
    /// Reset text opacity to full visibility
    /// </summary>
    void ResetOpacity()
    {
        // Set text back to full opacity
        Color color = text.color;
        color.a = 1f;
        text.color = color;
    }
    #endregion
}
