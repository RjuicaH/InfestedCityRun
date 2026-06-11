using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// Controla el contador de monedas recolectadas,
/// actualiza el texto en pantalla y reproduce sonido al recolectar.

public class CoinManager : MonoBehaviour
{
    public int coins = 0;
    public Text coinText;

    public AudioClip coinSound;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void AddCoin()
    {
        coins++;

        coinText.text = "Monedas: " + coins;

        if (coinSound != null)
        {
            audioSource.PlayOneShot(coinSound, 0.4f);
        }
    }
}