using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Creates realistic head bobbing effect during player movement.
/// Simulates natural head movement when walking or running.
/// </summary>
public class HeadbobSystem : MonoBehaviour {
	
	#region Head Bob Settings
	[Range(0.001f, 0.01f)]
	[Tooltip("Intensity of the head bob effect")]
	public float Amount = 0.002f;
	
	[Range(1f, 30f)]
	[Tooltip("Speed/frequency of the head bob oscillation")]
	public float Frequency = 10.0f;
	    
	[Range(10f, 100f)]
	[Tooltip("Smoothness of transitions between bob states")]
	public float Smooth = 10.0f;
	#endregion
	    
	#region Private Variables
	[Tooltip("Starting position of the camera for bob calculations")]
	Vector3 StartPos;
	#endregion
	
	#region Unity Lifecycle
	/// <summary>
	/// Store the initial local position for bob calculations
	/// </summary>
	void Start() {
		StartPos = transform.localPosition;
    }

	/// <summary>
	/// Check for movement input and handle head bob transitions
	/// </summary>
	void Update() {
	    CheckForHeadbobTrigger();
		StopHeadbob();
    }
    #endregion
    
	#region Head Bob Logic
	/// <summary>
	/// Check if player is moving to trigger head bob
	/// </summary>
	private void CheckForHeadbobTrigger() {
		// Calculate input magnitude for movement detection
		float inputMagnitude = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).magnitude;
	        
		// Start head bob if player is moving
		if (inputMagnitude > 0) {
			StartHeadBob();
		}
	}
        
	/// <summary>
	/// Apply head bob effect using sine wave
	/// </summary>
	/// <returns>Current bob position offset</returns>
	private Vector3 StartHeadBob() {
		// Calculate vertical bob position using sine wave
		Vector3 pos = Vector3.zero;
		pos.y = Mathf.Sin(Time.time * Frequency) * Amount * 1.4f;
		
		// Apply bob to camera position relative to start position
		transform.localPosition = StartPos + pos;
		    
		return pos;
	}
	
	/// <summary>
	/// Smoothly return camera to original position when not moving
	/// </summary>
	private void StopHeadbob() {
		// Check if camera is close enough to start position
		if (Vector3.Distance(transform.localPosition, StartPos) < 0.001f) return;
		
		// Smoothly interpolate back to start position
		transform.localPosition = Vector3.Lerp(transform.localPosition, StartPos, Smooth * Time.deltaTime);
	}
	#endregion
}
