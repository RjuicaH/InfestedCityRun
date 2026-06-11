using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// Controla el estado general del juego, incluyendo la derrota y el reinicio.

public class GameManager : MonoBehaviour
{
    public GameObject gameOverPanel;

    public AudioClip gameOverSound;

    private AudioSource audioSource;

    private bool gameOver = false;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        gameOver = true;

        if (gameOverSound != null)
        {
            audioSource.PlayOneShot(gameOverSound);
        }

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}