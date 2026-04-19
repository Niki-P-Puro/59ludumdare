using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gamemanager : MonoBehaviour {
	float regulareventtimer = 0f;
	[SerializeField]float regulareventinterval = 60f;
	[SerializeField]    float regulareventchance = 0.3f;
    private	float currency = 0;
    [SerializeField] public List<GameObject> radarboxes = new List<GameObject>();
    // Use this for initialization
    void Start () {
		radarboxes = new List<GameObject>(GameObject.FindGameObjectsWithTag("RadarBox"));
    }
	
	// Update is called once per frame
	void Update () {

        regulareventtimer += Time.deltaTime;

        if (regulareventtimer >= regulareventinterval)
        {
            regulareventtimer = 0f;
            Regularevent();
        }
    }
	public void AddCurrency(float amount) {
		currency += amount;
    }
	public void RemoveCurrency(float amount)
	{
        currency -= amount;
        if (currency < 0f) currency = 0f;
	}
	public float ReadCurrency()
	{
		return currency;
	}
	void Regularevent()
	{
        if (radarboxes == null || radarboxes.Count == 0) return;

        int idx = Random.Range(0, radarboxes.Count);
        GameObject chosen = radarboxes[idx];

        // Major event: break a radar box
        if (Random.value <= regulareventchance)
        {
            RadarBox rb = chosen.GetComponent<RadarBox>();
            if (rb != null)
            {
                rb.broken = true;
            }
            else
            {
                // Fallback: disable to still show visible change if RadarBox component missing
                //chosen.SetActive(false);
            }
        }
        else
        {
            // Minor visible event so "something happens" more consistently:
            // a short shake animation of the chosen radar box
            StartCoroutine(MinorEventShake(chosen));
        }
    }

    IEnumerator MinorEventShake(GameObject box)
    {
        if (box == null) yield break;

        Transform t = box.transform;
        Vector3 original = t.localPosition;
        float duration = 0.6f;
        float elapsed = 0f;
        float magnitude = 0.08f;

        while (elapsed < duration)
        {
            float x = (Random.value * 2f - 1f) * magnitude;
            float y = (Random.value * 2f - 1f) * magnitude;
            t.localPosition = original + new Vector3(x, y, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        t.localPosition = original;
    }
}
