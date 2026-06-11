using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Genera contenido aleatorio sobre una plataforma:
/// zombie, obstáculo o moneda.
/// </summary>
public class TileContentSpawner : MonoBehaviour
{
    public GameObject zombiePrefab;
    public GameObject[] obstaclePrefabs;
    public GameObject coinPrefab;
    public Material coinMaterial;
    public float carRowChance = 0.1f;

    public float[] lanePositions = { -3f, 0f, 3f };

    void Start()
    {
        SpawnRandomContent();
    }

    void SpawnRandomContent()
    {
        int randomContent = Random.Range(0, 3);
        int randomLane = Random.Range(0, lanePositions.Length);

        if (Random.value < carRowChance)
        {
            SpawnCarRow();
            return;
        }

        GameObject prefabToSpawn = null;
        Vector3 spawnScale = Vector3.one;
        float spawnY = 1f;
        Quaternion spawnRotation = Quaternion.identity;

        if (randomContent == 0)
        {
            prefabToSpawn = zombiePrefab;
            spawnScale = new Vector3(1f, 1f, 1f);
            spawnY = 0.4f;
            spawnRotation = Quaternion.Euler(0f, 180f, 0f);
        }
        else if (randomContent == 1)
        {
            int randomCar = Random.Range(0, obstaclePrefabs.Length);

            prefabToSpawn = obstaclePrefabs[randomCar];
            spawnScale = new Vector3(5f, 5f, 5f);
            spawnY = 0.5f;

            int randomDirection = Random.Range(0, 2);
            spawnRotation = randomDirection == 0
                ? Quaternion.Euler(0f, 0f, 0f)
                : Quaternion.Euler(0f, 180f, 0f);
        }
        else if (randomContent == 2)
        {
            prefabToSpawn = coinPrefab;
            spawnScale = new Vector3(0.8f, 0.15f, 0.8f);
            spawnY = 1.5f;
            spawnRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        Vector3 spawnPosition = new Vector3(
            lanePositions[randomLane],
            spawnY,
            transform.position.z + 5f
        );

        GameObject spawnedObject = Instantiate(
            prefabToSpawn,
            spawnPosition,
            spawnRotation
        );

        spawnedObject.transform.localScale = spawnScale;


        if (randomContent == 2)
        {
            Renderer coinRenderer = spawnedObject.GetComponent<Renderer>();

            if (coinRenderer != null && coinMaterial != null)
            {
                coinRenderer.material = coinMaterial;
            }
        }
    }

    void SpawnCarRow()
    {
        foreach (float laneX in lanePositions)
        {
            int randomCar = Random.Range(0, obstaclePrefabs.Length);

            Vector3 position = new Vector3(
                laneX,
                0.5f,
                transform.position.z + 5f
            );

            int randomDirection = Random.Range(0, 2);

            Quaternion rotation = randomDirection == 0
                ? Quaternion.Euler(0f, 0f, 0f)
                : Quaternion.Euler(0f, 180f, 0f);

            GameObject car = Instantiate(
                obstaclePrefabs[randomCar],
                position,
                rotation
            );

            car.transform.localScale = new Vector3(5f, 5f, 5f);
        }
    }
}