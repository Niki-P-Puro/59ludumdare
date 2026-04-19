using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Birdsoundcontroller : MonoBehaviour {
	public AudioClip[] birdClips;
	public AudioSource audioSource;
	public float baseInterval = 12f; // base interval in seconds
	public float randominterval = 7f;        // +/- jitter in seconds

	private float nextPlayTime;

	void Start () {
		if (audioSource == null)
			audioSource = GetComponent<AudioSource>();

		ScheduleNext();
	}
	
	// Update is called once per frame
	void Update () {
		if (Time.time >= nextPlayTime) {
			PlayRandomClip();
			ScheduleNext();
		}
	}

	private void ScheduleNext()
    {
        float offset = Random.Range(-randominterval, randominterval);
        float interval = Mathf.Max(0.01f, baseInterval + offset); // ensure positive
        nextPlayTime = Time.time + interval;
    }

    private void PlayRandomClip()
    {
        if (audioSource == null)
            return;

        if (birdClips != null && birdClips.Length > 0)
        {
            int idx = Random.Range(0, birdClips.Length);
            AudioClip clip = birdClips[idx];
            if (clip != null)
                audioSource.PlayOneShot(clip);
        }
        else if (audioSource.clip != null)
        {
            audioSource.Play();
        }
    }
}
