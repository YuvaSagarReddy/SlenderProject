using UnityEngine;

/// <summary>
/// Manages game state UI including win/lose screens and audio feedback.
/// Handles screen transitions and game termination after win/lose conditions.
/// </summary>
public class CanvasController : MonoBehaviour
{
    #region Audio System
    [Header("Audio Source")]
    [Tooltip("Audio source for playing game state sounds")]
    public AudioSource source;
    #endregion

    #region Win State UI
    [Header("You Win")]
    [Tooltip("UI object displayed when player wins")]
    public GameObject youWinObject;
    
    [Tooltip("Sound played when player wins")]
    public AudioClip WinSound;
    #endregion

    #region Lose State UI
    [Header("You Lose")]
    [Tooltip("UI object displayed when player loses")]
    public GameObject youLooseObject;
    
    [Tooltip("Sound played when player loses")]
    public AudioClip LooseSound;
    #endregion

    #region Screen Effects
    [Header("Screen Effects")]
    [Tooltip("Low resolution filter object")]
    public GameObject lowResFilterObject;
    
    [Tooltip("White screen overlay for transitions")]
    public GameObject WhiteScreen;
    #endregion

    #region State Management
    [Tooltip("Flag to prevent multiple sound plays")]
    public bool PlaySound = true;
    #endregion

    #region Win Condition
    /// <summary>
    /// Trigger win UI and handle game completion
    /// </summary>
    public void TriggerWinUI()
    {
        // Activate win screen elements
        WhiteScreen.SetActive(true);
        youWinObject.SetActive(true);
        lowResFilterObject.SetActive(false);

        // Play win sound if not already played
        if (PlaySound)
        {
            source.PlayOneShot(WinSound);
            PlaySound = false;
        }

        // Quit game after sound finishes playing
        if (!source.isPlaying && !PlaySound)
        {
            Application.Quit();
            Debug.Log("Quit game");
        }
    }
    #endregion

    #region Lose Condition
    /// <summary>
    /// Trigger lose UI and handle game over
    /// </summary>
    public void OnEnemyAttack()
    {
        // Activate lose screen elements
        WhiteScreen.SetActive(true);
        youLooseObject.SetActive(true);
        lowResFilterObject.SetActive(false);
        
        // Play lose sound if not already played
        if (PlaySound)
        {
            source.PlayOneShot(LooseSound);
            PlaySound = false;
        }

        // Quit game after sound finishes playing
        if (!source.isPlaying && !PlaySound)
        {
            Application.Quit();
            Debug.Log("Quit game");
        }
    }
    #endregion
}
