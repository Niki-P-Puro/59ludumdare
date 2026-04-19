using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;

public class RadarScreen : MonoBehaviour {
	[SerializeField] public List<GameObject> radarboxes = new List<GameObject>(); // assign in inspector or at runtime
	[SerializeField] Slider uploadslider;
	[SerializeField] float baseUploadSpeed = 10f;
	[SerializeField] float perBoxBonus = 5f;
	float uploadspeed = 0f;
	Gamemanager gamemanager;
	float uploadprogress = 0f;
    float uploadprogressmax = 100f;
	float bytevalue = 0f;
	[SerializeField] float baseByteValueMax = 1000f;
	[SerializeField] float hardMaxByteValue = 14000f;
	float bytevaluemax = 0f;
	float percentage = 0f;
	public Text Sizetext,Currencytext;

	int uploadsCompleted = 0;

    void Start () {
		if (uploadslider == null) uploadslider = GetComponentInChildren<Slider>();
		uploadsCompleted = 0;
		CreateNewUpload();
		gamemanager = GameObject.FindObjectOfType<Gamemanager>();
    }

	void Update()
	{
		UpdateUploadSpeedFromRadarBoxes();
		AdvanceUpload();
		percentage = (bytevalue / bytevaluemax) * 100f;
		percentage = Mathf.Clamp01(percentage / 100f) * 100f;
		if (uploadslider != null)
		{
			uploadslider.value = percentage;
		}
		if (Sizetext != null)
		{
			Sizetext.text = string.Format("{0} / {1} bytes \nUpload speed: {2} bytes/sec", Mathf.FloorToInt(bytevalue), Mathf.FloorToInt(bytevaluemax), Mathf.Floor(uploadspeed));
		}
		if (Currencytext != null)
		{
			Currencytext.text = string.Format("Currency: {0}", Mathf.FloorToInt(gamemanager != null ? gamemanager.ReadCurrency() : 0f));
		}
	}
	void UpdateUploadSpeedFromRadarBoxes() {
		if (radarboxes == null || radarboxes.Count == 0) {
			// no boxes -> use base total upload speed
			uploadspeed = baseUploadSpeed;
			return;
		}

		int broken = 0;
		int notBroken = 0;
		foreach (var go in radarboxes) {
			if (go == null) continue;
			bool isBroken = IsRadarBoxBroken(go);
			if (isBroken) broken++; else notBroken++;
		}

		if (broken >= radarboxes.Count) {
			// all broken -> no upload speed
			uploadspeed = 0f;
			return;
		}

		// Total upload capacity is baseUploadSpeed.
		// Each box contributes equally: perBox = baseUploadSpeed / totalBoxes.
		// Active speed = perBox * numberOfNotBrokenBoxes.
		float perBox = baseUploadSpeed / (float)radarboxes.Count;
		float computed = perBox * notBroken;

		// if at least one broken (but not all) reduce whole thing by 10%
		if (broken > 0) computed *= Mathf.Pow(0.9f, broken);

		uploadspeed = computed;
		print("Boxes total: " + radarboxes.Count + ", Broken: " + broken + ", Not Broken: " + notBroken + ", UploadSpeed: " + uploadspeed);
	}

	bool IsRadarBoxBroken(GameObject go) {
		// Prefer strongly-typed RadarBox component with public bool 'broken'
		var typed = go.GetComponent<RadarBox>();
		if (typed != null) {
			return typed.broken;
		}

		// if no information available assume not broken
		return false;
	}
	//AHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHH
	void AdvanceUpload() {
		if (uploadspeed <= 0f) return;
		if (bytevalue >= bytevaluemax) return;
		bytevalue += uploadspeed * Time.deltaTime; // adds uploadspeed per second
		if (bytevalue >= bytevaluemax) {
			bytevalue = bytevaluemax;
			OnUploadComplete();
		}
	}

	void CreateNewUpload() {
		// Reduced scaling: increase the max upload size more slowly as uploadsCompleted grows.
		float scaledMax = Mathf.Min(baseByteValueMax * (1f + uploadsCompleted * 0.25f), hardMaxByteValue);
		// Reduced secondary bound growth to keep sizes smaller for longer.
		float otherBound = 100f * (1f + uploadsCompleted * 0.5f);
		// Ensure the upper bound is at least scaledMax
		float upper = Mathf.Max(scaledMax, otherBound);
		// Pick a random value between scaledMax and upper, but at least otherBound
		bytevaluemax = Mathf.Max(Random.Range(baseByteValueMax, upper), otherBound);
		print(scaledMax + " " + otherBound + " " + bytevaluemax);
		// Start each new upload at zero progress (bytevalue is only used by AdvanceUpload for progress)
		bytevalue = 0f;
		uploadprogress = 0f;
	}

	void OnUploadComplete() {
		// placeholder for completion logic
		gamemanager.AddCurrency(bytevaluemax/100f); // reward player with currency equal to the upload size
        uploadprogress = uploadprogressmax;
		uploadsCompleted++;
		CreateNewUpload();
	}
	private int upgradeCount = 0;
private const int MaxUpgrades = 5;
private const float UpgradeCost = 500f;
private const float UpgradeMultiplier = 1.2f;

public void TryToUpgrade() //https://www.youtube.com/watch?v=OSYmTw6_bjc
{
	// increase base upload speed by 20% for each upgrade, up to a max of 5 upgrades (3.2x speed)
	if (upgradeCount >= MaxUpgrades)
	{
		print("Max upgrades reached!");
		return;
	}

	if (gamemanager.ReadCurrency() >= UpgradeCost)
	{
		gamemanager.RemoveCurrency(UpgradeCost);
		baseUploadSpeed *= UpgradeMultiplier;
		upgradeCount++;
	}
	else
	{
		print("Not enough currency to upgrade!");
	}
}
    }
