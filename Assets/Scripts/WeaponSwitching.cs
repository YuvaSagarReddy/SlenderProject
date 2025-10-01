using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages weapon switching between different weapons in the player's inventory.
/// Cycles through weapons using Q key and activates/deactivates them accordingly.
/// </summary>
public class WeaponSwitching : MonoBehaviour
{
    #region Weapon Selection
    [Header("Selection goes off Children of WeaponHolder")]
    [Tooltip("Currently selected weapon index (0-based)")]
    public int selectedWeapon = 0;
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Initialize weapon selection on start
    /// </summary>
    void Start()
    {
        SelectWeapon();
    }

    /// <summary>
    /// Handle weapon switching input
    /// </summary>
    void Update()
    {
        // Check for weapon switch input (Q key)
        if (Input.GetKeyDown(KeyCode.Q))
        {
            CycleWeapon();
        }
    }
    #endregion

    #region Weapon Cycling
    /// <summary>
    /// Cycle to the next weapon in the inventory
    /// </summary>
    private void CycleWeapon()
    {
        // Check if we're at the last weapon
        if (selectedWeapon >= transform.childCount - 1)
        {
            // Loop back to first weapon
            selectedWeapon = 0;
        }
        else
        {
            // Move to next weapon
            selectedWeapon++;
        }

        // Apply the weapon selection
        SelectWeapon(); 
    }
    #endregion

    #region Weapon Management
    /// <summary>
    /// Activate the selected weapon and deactivate all others
    /// </summary>
    void SelectWeapon()
    {
        int i = 0;
        
        // Iterate through all child weapons
        foreach (Transform weapon in transform)
        {
            // Activate only the selected weapon, deactivate all others
            weapon.gameObject.SetActive(i == selectedWeapon);
            i++;
        }
    }
    #endregion
}
