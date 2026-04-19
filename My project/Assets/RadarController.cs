using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadarController : MonoBehaviour {
	// The radar controller is responsible for controlling the radar system in the game. It will be responsible for updating the radar display and managing the radar's functionality.
	// y rotation axis is the direction it will rotate around
	float rotationSpeed = 100f; // The speed at which the radar rotates
	RadarBox radarBox; // Reference to the radar box that will be updated by the radar controller
					   // Use this for initialization
	void Start() {
		radarBox = gameObject.transform.parent.GetComponentInChildren<RadarBox>(); // Get the radar box component from the radar box game object
	}
    // only here for visuals, the radar box is what actually controls the functionality of the radar, this just rotates the radar for visual effect. The radar box will stop the radar from rotating when it is broken, and will allow it to rotate when it is fixed.
    // Update is called once per frame
    void Update() {
		if (!radarBox.broken)
		{
			transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
		}
	}
}
