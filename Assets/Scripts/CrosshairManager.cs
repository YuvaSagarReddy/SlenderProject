using UnityEngine;

/// <summary>
/// Manages the crosshair and ammunition count UI visibility based on weapon state.
/// Shows/hides crosshair and ammo counter when weapons are equipped/unequipped.
/// </summary>
public class CrosshairManager : MonoBehaviour
{
    #region UI References
    [Tooltip("Reference to the gun GameObject to track weapon state")]
    public GameObject gun;
    
    [Tooltip("Crosshair UI element to show/hide")]
    public GameObject crosshair;
    
    [Tooltip("Ammunition count UI element to show/hide")]
    public GameObject AmmoCount;
    #endregion

    #region Unused Variables (Legacy)
    // These variables are declared but not used in the current implementation
    TMPro.TMP_Text text;
    int count;
    float fadeSpeed = 0.5f;
    Color originalColor;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Update UI visibility based on weapon state
    /// </summary>
    void Update()
    {
        // Show/hide crosshair based on gun active state
        if (gun != null && crosshair != null)
        {
            crosshair.SetActive(gun.activeInHierarchy);
        }

        // Show/hide ammunition count based on gun active state
        if (gun != null && AmmoCount != null)
        {
            AmmoCount.SetActive(gun.activeInHierarchy);
        }
    }
    #endregion
}
