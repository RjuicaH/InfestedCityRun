using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


/// Calcula el puntaje según la distancia recorrida por el jugador.
/// Actualiza el texto de puntaje en pantalla.

public class ScoreManager : MonoBehaviour
{
    public Transform player;
    public Text scoreText;

    private float startZ;

    void Start()
    {
        startZ = player.position.z;
    }

    void Update()
    {
        float distance = player.position.z - startZ;
        int score = Mathf.FloorToInt(distance);

        scoreText.text = "Puntaje: " + score.ToString("000000");
    }
}