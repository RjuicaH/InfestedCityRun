using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TileSpawner : MonoBehaviour
{
    public GameObject tilePrefab;
    public int initialTiles = 10;
    public float tileLength = 10f;

    public CityDecorationSpawner cityDecorationSpawner;

    private float nextSpawnZ = 0f;

    void Start()
    {
        for (int i = 0; i < initialTiles; i++)
        {
            SpawnTile();
        }
    }

    public void SpawnTile()
    {
        Vector3 spawnPosition = new Vector3(0f, 0f, nextSpawnZ);

        Instantiate(tilePrefab, spawnPosition, Quaternion.identity);

        if (cityDecorationSpawner != null)
        {
            cityDecorationSpawner.SpawnDecoration(nextSpawnZ);
        }

        nextSpawnZ += tileLength;
    }
}
