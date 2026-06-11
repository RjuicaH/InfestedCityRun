using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CityDecorationSpawner : MonoBehaviour
{
    public GameObject[] buildingPrefabs;

    public float leftX = -12f;
    public float rightX = 12f;
    public float buildingY = 0f;

    public float tileLength = 10f;

    public Vector3 buildingScale = new Vector3(3f, 3f, 3f);

    public void SpawnDecoration(float tileZ)
    {
        if (buildingPrefabs.Length == 0)
            return;

        SpawnBuilding(leftX, tileZ, 90f);
        SpawnBuilding(rightX, tileZ, 270f);
    }

    void SpawnBuilding(float xPosition, float tileZ, float rotationY)
    {
        int randomIndex = Random.Range(0, buildingPrefabs.Length);

        Vector3 position = new Vector3(
            xPosition,
            buildingY,
            tileZ
        );

        Quaternion rotation = Quaternion.Euler(0f, rotationY, 0f);

        GameObject building = Instantiate(
            buildingPrefabs[randomIndex],
            position,
            rotation
        );

        building.transform.localScale = buildingScale;
    }
}