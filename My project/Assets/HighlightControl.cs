using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HighlightControl : MonoBehaviour {
	public float mindistance = 0.5f;
	GameObject Player;
    // Use this for initialization
    void Start () {
		Player = GameObject.Find("Player");
    }
	
	// Update is called once per frame
	void Update () {
		if (Player != null)
		{
			if (Vector3.Distance(Player.transform.position, transform.position) < mindistance)
			{
				GetComponent<Renderer>().material.SetFloat("_Highlight", 1);
			}
			else
			{
				GetComponent<Renderer>().material.SetFloat("_Highlight", 0);
			}
		}
	}
}
