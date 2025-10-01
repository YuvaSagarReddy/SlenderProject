using System;
using UnityEngine;

/// <summary>
/// Creates realistic weapon sway effect based on mouse movement.
/// Different weapons have different sway characteristics for immersion.
/// </summary>
public class WeaponSway : MonoBehaviour
{
    #region Sway Settings
    [Header("Sway Settings")]
    [Tooltip("Smoothness of sway transitions")]
    [SerializeField] private float smooth;
    
    [Tooltip("Multiplier for sway intensity")]
    [SerializeField] private float multiplier;
    #endregion

    #region References
    [Tooltip("Reference to weapon switching system")]
    private WeaponSwitching weaponSwitching;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Get reference to weapon switching component
    /// </summary>
    void Start()
    {
        weaponSwitching = GetComponent<WeaponSwitching>();
    }

    /// <summary>
    /// Update weapon sway based on current weapon and mouse input
    /// </summary>
    private void Update()
    {
        // Get currently selected weapon
        int currentWeapon = weaponSwitching.selectedWeapon;
        // Weapon 0 = Flashlight
        // Weapon 1 = Shotgun

        // Set sway parameters based on weapon type
        SetWeaponSwayParameters(currentWeapon);

        // Apply weapon sway effect
        ApplyWeaponSway();
    }
    #endregion

    #region Weapon Configuration
    /// <summary>
    /// Set sway parameters based on weapon type
    /// </summary>
    /// <param name="currentWeapon">Currently selected weapon index</param>
    private void SetWeaponSwayParameters(int currentWeapon)
    {
        if (currentWeapon == 0)
        {
            // Flashlight - lighter, more responsive sway
            smooth = 7.5f;
            multiplier = 5f;
        }
        else if (currentWeapon == 1)
        {
            // Shotgun - heavier, more pronounced sway
            smooth = 4f;
            multiplier = 8f;
        }
    }
    #endregion

    #region Sway Application
    /// <summary>
    /// Apply weapon sway effect based on mouse input
    /// </summary>
    private void ApplyWeaponSway()
    {
        // Get mouse input and apply multiplier
        float mouseX = Input.GetAxisRaw("Mouse X") * multiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * multiplier;

        // Calculate target rotation based on mouse movement
        Quaternion rotationX = Quaternion.AngleAxis(-mouseY, Vector3.right);
        Quaternion rotationY = Quaternion.AngleAxis(mouseX, Vector3.up);

        // Combine rotations
        Quaternion targetRotation = rotationX * rotationY;

        // Smoothly interpolate to target rotation
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smooth * Time.deltaTime);
    }
    #endregion
}