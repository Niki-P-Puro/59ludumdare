using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RadarBox : MonoBehaviour {
	public bool broken = false;

	private Light childLight;
	private bool prevBroken;
	public AudioSource audioSource;	
	public AudioClip workingsound, fixSound;
    void Start () {
		childLight = GetComponentInChildren<Light>();
		if (childLight == null) {
			Debug.LogWarning(name + " has no child Light. Please add a Light as a child to see status color.");
		}
		prevBroken = broken;
		UpdateLight();
		if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
				gameObject.AddComponent<AudioSource>();
                print("No AudioSource found on " + name + ", adding one for sound effects.");
                audioSource = GetComponent<AudioSource>();

            }
			audioSource.loop = true;
			audioSource.clip = workingsound;

        }
    }

	void Update () {
		// Detect clicks on this object or its children (including the child Light)
		if (Input.GetMouseButtonDown(0) && Camera.main != null) {
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			RaycastHit hit;
			if (Physics.Raycast(ray, out hit, 100f)) {
				if (childLight != null && hit.collider.gameObject == childLight.gameObject) {
					// Only attempt to fix if it's broken
					if (broken) {
						Transform playerT = null;
						GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
						if (playerGO != null) playerT = playerGO.transform;
						else if (Camera.main != null) playerT = Camera.main.transform;

						if (playerT != null && Vector3.Distance(playerT.position, transform.position) <= 3f) {
							broken = false;
							UpdateLight();
							if (audioSource != null && fixSound != null) {
								audioSource.PlayOneShot(fixSound);
							}
						}
					}
				}
			}
		}

		if (broken != prevBroken) {
			UpdateLight();
			prevBroken = broken;
		}
		

		if (!broken)
        {
            if (audioSource != null)
            {
                if (workingsound != null && audioSource.clip != workingsound)
                {
                    audioSource.clip = workingsound;
                }

                audioSource.loop = true;

                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
        }
        else
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }

	void OnMouseDown() {
		// Only attempt to fix if it's broken
		if (!broken) return;

		Transform playerT = null;
		GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
		if (playerGO != null) playerT = playerGO.transform;
		else if (Camera.main != null) playerT = Camera.main.transform;

		if (playerT == null) return;

		if (Vector3.Distance(playerT.position, transform.position) <= 3f) {
			broken = false;
			UpdateLight();
			if (audioSource != null && fixSound != null) {
				audioSource.PlayOneShot(fixSound);
			}
		}
	}

	private void UpdateLight() {
		if (childLight == null) return;
		childLight.color = broken ? Color.red : Color.green;
		childLight.gameObject.GetComponent<Renderer>().material.color = childLight.color; // Update the material color to match the light color
    }
	public void Break() {
		broken = true;
		UpdateLight();
    }
}
