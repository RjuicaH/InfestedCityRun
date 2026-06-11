using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// Hace que el zombie avance constantemente hacia el jugador.

public class ZombieMovement : MonoBehaviour
{
    public float speed = 4f;

    void Update()
    {
        transform.position += Vector3.back * speed * Time.deltaTime;
    }
}