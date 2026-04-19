using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabletMap : MonoBehaviour
{
    public GameObject map0, map1, map2, map3, map4;

    public Gamemanager gamemanager;

    public bool[] mapActive;
    public GameObject[] maps;

    public RectTransform playermark;
    public Transform player;

    Vector3 playerSpawnPos;
    Vector2 markerSpawnPos;

    void Start()
    {
        gamemanager = GameObject.Find("GameManager").GetComponent<Gamemanager>();

        maps = new GameObject[] { map0, map1, map2, map3, map4 };

        mapActive = new bool[gamemanager.radarboxes.Count];

        playermark = GameObject.Find("PlayerMark").GetComponent<RectTransform>();
        player = GameObject.Find("Player").transform;

        playerSpawnPos = player.position;
        markerSpawnPos = playermark.anchoredPosition;
    }

    void Update()
    {
        mapActive = new bool[gamemanager.radarboxes.Count];
        if (gamemanager == null || player == null || playermark == null) return;

        // -----------------------
        // PLAYER DELTA POSITION
        // -----------------------
        Vector3 delta = player.position - playerSpawnPos;

        float mapSize = 714.2857f;

        float mapX = markerSpawnPos.x - (delta.x / 1000f) * mapSize;
        float mapY = markerSpawnPos.y + (delta.z / 1000f) * mapSize;

        playermark.anchoredPosition = new Vector2(mapX, mapY);

        // -----------------------
        // ROTATION (ONLY ONCE)
        // -----------------------
        playermark.localRotation = Quaternion.Euler(0f, 0f, player.eulerAngles.y);

        // -----------------------
        // RADAR SYNC
        // -----------------------
        int syncCount = Mathf.Min(gamemanager.radarboxes.Count, mapActive.Length);

        for (int i = 0; i < syncCount; i++)
        {
            var go = gamemanager.radarboxes[i];
            if (go == null) continue;

            var box = go.GetComponent<RadarBox>();
            if (box == null) continue;

            mapActive[i] = box.broken;
        }

        // -----------------------
        // UI UPDATE
        // -----------------------
        for (int i = 0; i < maps.Length; i++)
        {
            if (i >= mapActive.Length) continue;

            var img = maps[i].GetComponent<Image>();
            if (img == null) continue;

            img.color = mapActive[i] ? Color.red : Color.green;
        }
    }
}