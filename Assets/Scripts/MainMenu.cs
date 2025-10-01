using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Manages the main menu UI navigation and scene transitions.
/// Handles menu panel switching, game start, and escape key functionality.
/// </summary>
public class MainMenu : MonoBehaviour
{
    #region UI References
    [Tooltip("Main menu panel")]
    public GameObject menu;
    
    [Tooltip("Volume settings panel")]
    public GameObject volume;
    
    [Tooltip("Credits panel")]
    public GameObject credits;
    
    [Tooltip("Loading screen panel")]
    public GameObject loading;
    #endregion

    #region Scene Management
    [Tooltip("Name of the scene to load when starting the game")]
    public string sceneName;
    
    [Tooltip("Name of the main menu scene for escape key functionality")]
    public string mainMenuSceneName = "Menu";
    #endregion

    #region Menu Navigation
    /// <summary>
    /// Open the volume settings panel
    /// </summary>
    public void openVolume()
    {
        menu.SetActive(false);
        volume.SetActive(true);
    }
    
    /// <summary>
    /// Open the credits panel
    /// </summary>
    public void openCredits()
    {
        menu.SetActive(false);
        credits.SetActive(true);
    }
    
    /// <summary>
    /// Return to the main menu from sub-panels
    /// </summary>
    public void goBack()
    {
        volume.SetActive(false);
        credits.SetActive(false);
        menu.SetActive(true);
    }
    #endregion

    #region Game Control
    /// <summary>
    /// Quit the application
    /// </summary>
    public void quitGame()
    {
        Application.Quit();
    }

    /// <summary>
    /// Start the game and load the main scene
    /// </summary>
    public void playGame()
    {
        StartCoroutine(LoadScene());
        menu.SetActive(false);
    }
    #endregion

    #region Unity Lifecycle
    /// <summary>
    /// Handle escape key to return to main menu
    /// </summary>
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
    #endregion

    #region Scene Loading
    /// <summary>
    /// Coroutine to load the game scene with loading screen
    /// </summary>
    /// <returns>IEnumerator for coroutine execution</returns>
    IEnumerator LoadScene()
    {
        // Hide menu and show loading screen
        menu.SetActive(false);
        loading.SetActive(true);
        
        // Wait for loading screen to be visible
        yield return new WaitForSeconds(1f);
        
        // Load the target scene
        SceneManager.LoadScene(sceneName);
    }
    #endregion
}
