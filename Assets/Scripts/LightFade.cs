
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; 

/// <summary>
/// Comprehensive weapon system combining shooting mechanics, lighting effects, and weapon animations.
/// Handles shotgun functionality with muzzle flash, light decay, reloading, and running animations.
/// </summary>
public class LightFade : MonoBehaviour
{
    #region UI Components
    [Tooltip("Text component for displaying ammunition count")]
    public TextMeshProUGUI ammoText;
    
    [Tooltip("Total ammunition available (unused in current implementation)")]
    private float TotalAmmo;
    #endregion

    #region Light System
    [Tooltip("Light component for muzzle flash effect")]
    public Light myLight;
    
    [Tooltip("Flag to track if empty shot has been attempted")]
    private bool HasTriedEmpty = false;
    
    [Header("Light Settings")]
    [Tooltip("Maximum intensity of muzzle flash light")]
    public float LightIntensity = 20f;
    
    [Tooltip("Maximum range of muzzle flash light")]
    public float LightRange = 20f;
    
    [Tooltip("GameObject for muzzle flare visual effect")]
    public GameObject FlareSourece;
    
    [Tooltip("Speed at which light range decays after shooting")]
    public float RangeDecaySpeed = 5f;
    
    [Tooltip("Speed at which light intensity decays after shooting")]
    public float IntensityDecaySpeed = 5f;
    #endregion

    #region Audio System
    [Header("Sound Settings")]
    [Tooltip("Audio source for weapon sounds")]
    public AudioSource source;
    
    [Tooltip("Sound played when weapon is equipped")]
    public AudioClip WakeSound;
    
    [Tooltip("Sound played when weapon is fired")]
    public AudioClip FireSound;
    
    [Tooltip("Sound played when trying to fire with no ammunition")]
    public AudioClip DryFireSound;
    
    [Tooltip("Sound played during reload sequence")]
    public AudioClip ReloadSound;
    #endregion

    #region Weapon Mechanics
    [Header("Gun Settings")]
    [Tooltip("First-person camera for raycast origin")]
    public Camera fpsCam;
    
    [Tooltip("Attack point for raycast (unused in current implementation)")]
    public Transform attackPoint;
    
    [Tooltip("Raycast hit information")]
    public RaycastHit rayHit;
    
    [Tooltip("Layer mask for enemy detection")]
    public LayerMask whatIsEnemy;
    
    [Tooltip("Damage dealt to enemies")]
    public int damage;
    
    [Tooltip("Bullet spread for realistic shooting")]
    public float spread;
    
    [Tooltip("Maximum shooting range")]
    public float range;
    
    [Tooltip("Current ammunition count")]
    public float AmmoCount;
    
    [Tooltip("Flag indicating if weapon needs reloading")]
    public bool NeedsReloading;
    #endregion

    #region Reload System
    [Header("Reloading")]
    [Tooltip("Time required to complete reload")]
    public float reloadTime = 2f;
    
    [Tooltip("Flag indicating if currently reloading")]
    private bool isReloading = false;

    [Tooltip("Original position of gun model")]
    private Vector3 originalPosition;
    
    [Tooltip("Transform of the gun model for animations")]
    public Transform gunModel;
    
    [Tooltip("Offset for gun position during reload")]
    public Vector3 reloadOffset = new Vector3(0, -0.3f, 0);
    
    [Tooltip("Speed of gun sliding animation during reload")]
    public float reloadSlideSpeed = 5f;
    #endregion

    #region Running Animation
    [Header("Running Animation")]
    [Tooltip("Offset for gun position when running")]
    public Vector3 runOffset = new Vector3(0, -0.1f, -0.1f);
    
    [Tooltip("Flag indicating if running animation is active")]
    private bool isRunningSlide = false;
    #endregion




    #region Unity Lifecycle
    /// <summary>
    /// Initialize gun model position for animations
    /// </summary>
    void Start()
    {
        originalPosition = gunModel.localPosition;
    }

    /// <summary>
    /// Initialize weapon when equipped (gun comes out)
    /// </summary>
    void OnEnable()
    {
        // Randomize pitch for audio variety
        source.pitch = Random.Range(0.75f, 1.25f);
        Debug.Log("Current Pitch: " + source.pitch);

        // Play weapon equip sound
        source.PlayOneShot(WakeSound);
        Debug.Log("Current Pitch: " + source.pitch);

        // Reset light and flare effects
        myLight.intensity = 0;
        myLight.range = 0;
        FlareSourece.SetActive(false);

        // Reset empty shot flag
        HasTriedEmpty = false;
    }


    #region Public Variables
    [Tooltip("Flag indicating if currently shooting")]
    public bool isShooting;
    #endregion

    #region Main Update Loop
    /// <summary>
    /// Main update loop handling input, UI updates, and animations
    /// </summary>
    void Update()
    {
        // Update ammunition display
        ammoText.text = $"{AmmoCount:00} Bullets";
        
        // Handle shooting input
        HandleShootingInput();
        
        // Handle reload input
        HandleReloadInput();
        
        // Update empty state display
        UpdateEmptyStateDisplay();
        
        // Handle light decay
        if (myLight.range > 0 || myLight.intensity > 0) { FadeLights(); }
        
        // Handle running animation
        HandleRunningAnimation();
    }
    
    /// <summary>
    /// Handle shooting input and dry fire
    /// </summary>
    private void HandleShootingInput()
    {
        if (Input.GetMouseButtonDown(0) && !NeedsReloading && !Input.GetKey(KeyCode.LeftShift))
        {
            Shoot();
        }
        else if (Input.GetMouseButtonDown(0) && NeedsReloading)
        {
            source.PlayOneShot(DryFireSound);
        }
    }
    
    /// <summary>
    /// Handle reload input
    /// </summary>
    private void HandleReloadInput()
    {
        if (Input.GetKeyDown(KeyCode.R) && NeedsReloading && !isReloading)
        {
            StartCoroutine(Reload());
        }
    }
    
    /// <summary>
    /// Update ammunition display for empty states
    /// </summary>
    private void UpdateEmptyStateDisplay()
    {
        if (AmmoCount == 0 && !HasTriedEmpty)
        {
            ammoText.text = "Empty.";
        }
        else if (AmmoCount == 0 && HasTriedEmpty)
        {
            ammoText.text = "You're out.";
        }
    }
    
    /// <summary>
    /// Handle running animation for gun position
    /// </summary>
    private void HandleRunningAnimation()
    {
        if (Input.GetKey(KeyCode.LeftShift) && !isRunningSlide)
        {
            StartCoroutine(SlideGun(originalPosition + runOffset));
        }
        else if (!Input.GetKey(KeyCode.LeftShift) && isRunningSlide)
        {
            StartCoroutine(SlideGun(originalPosition));
        }
    }
    #endregion




    #region Shooting System
    /// <summary>
    /// Handle weapon firing with muzzle flash, audio, and damage
    /// </summary>
    void Shoot()
    {
        if (AmmoCount >= 1f)
        {
            // Reset pitch and create muzzle flash effect
            source.pitch = 1f;
            myLight.intensity = LightIntensity;
            myLight.range = LightRange;
            source.PlayOneShot(FireSound);

            // Toggle flare effect
            if (FlareSourece.active) { FlareSourece.SetActive(false); }
            FlareSourece.SetActive(true);
            
            // Consume ammunition and mark for reload
            AmmoCount -= 1f;
            NeedsReloading = true;

            // Perform raycast with bullet spread
            PerformRaycastWithSpread();
        }

        // Handle empty weapon state
        if (AmmoCount == 0f)
        {
            Debug.Log("DryFire");
            source.PlayOneShot(DryFireSound);
            HasTriedEmpty = true;
        }
    }
    
    /// <summary>
    /// Perform raycast with bullet spread for realistic shooting
    /// </summary>
    private void PerformRaycastWithSpread()
    {
        // Calculate bullet spread
        float x = Random.Range(-spread, spread);
        float y = Random.Range(-spread, spread);

        // Calculate direction with spread
        Vector3 direction = fpsCam.transform.forward + new Vector3(x, y, 0);

        // Perform raycast
        if (Physics.Raycast(fpsCam.transform.position, direction, out rayHit, range, whatIsEnemy))
        {
            Debug.Log(rayHit.collider.name);

            // Deal damage to enemy if hit
            if (rayHit.collider.CompareTag("Enemy"))
                rayHit.collider.GetComponent<AIBehavior>().TakeDamage(damage);
        }
    }
    #endregion

    #region Light System
    /// <summary>
    /// Gradually fade out muzzle flash light after shooting
    /// </summary>
    void FadeLights()
    {
        if (myLight.range > 0 || myLight.intensity > 0)
        {
            // Smoothly decay light intensity and range
            myLight.intensity = Mathf.Lerp(myLight.intensity, 0, Time.deltaTime * IntensityDecaySpeed);
            myLight.range = Mathf.Lerp(myLight.range, 0, Time.deltaTime * RangeDecaySpeed);
        }
        
        // Ensure light values don't go below zero
        if (myLight.range < 0 || myLight.intensity < 0)
        {
            myLight.intensity = 0;
            myLight.range = 0;
        }
    }
    #endregion


    #region Reload System
    /// <summary>
    /// Coroutine for weapon reload animation and mechanics
    /// </summary>
    /// <returns>IEnumerator for coroutine execution</returns>
    IEnumerator Reload()
    {
        isReloading = true;
        source.PlayOneShot(ReloadSound);

        Vector3 targetPosition = originalPosition + reloadOffset;

        // Animate gun sliding down
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * reloadSlideSpeed;
            gunModel.localPosition = Vector3.Lerp(originalPosition, targetPosition, t);
            yield return null;
        }

        // Wait for reload time
        yield return new WaitForSeconds(reloadTime);

        // Animate gun sliding back up
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * reloadSlideSpeed;
            gunModel.localPosition = Vector3.Lerp(targetPosition, originalPosition, t);
            yield return null;
        }

        // Complete reload
        NeedsReloading = false;
        isReloading = false;
        Debug.Log("Reload complete");
    }
    #endregion


    #region Ammunition System
    /// <summary>
    /// Add ammunition to the weapon (called by collectibles)
    /// </summary>
    /// <param name="amount">Number of bullets to add</param>
    public void MoreBullets(int amount)
    {
        AmmoCount += amount;
    }
    #endregion

    #region Animation System
    /// <summary>
    /// Coroutine for smooth gun position transitions (running animation)
    /// </summary>
    /// <param name="targetPosition">Target position for the gun</param>
    /// <returns>IEnumerator for coroutine execution</returns>
    IEnumerator SlideGun(Vector3 targetPosition)
    {
        isRunningSlide = targetPosition != originalPosition;

        Vector3 startPos = gunModel.localPosition;
        float t = 0f;

        // Smoothly animate to target position
        while (t < 1f)
        {
            t += Time.deltaTime * reloadSlideSpeed;
            gunModel.localPosition = Vector3.Lerp(startPos, targetPosition, t);
            yield return null;
        }
    }
    #endregion


}
