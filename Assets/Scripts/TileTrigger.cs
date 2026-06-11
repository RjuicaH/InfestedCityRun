using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// Detecta cuando el jugador avanza por el camino, genera una nueva plataforma
/// y mueve el trigger hacia adelante.

public class TileTrigger : MonoBehaviour
{
    public TileSpawner tileSpawner;
    public float moveDistance = 8f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tileSpawner.SpawnTile();

            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                transform.position.z + moveDistance
            );
        }
    }
}