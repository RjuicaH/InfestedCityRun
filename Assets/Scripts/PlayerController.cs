using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla al jugador: avance automático, cambio entre 3 carriles, salto y muerte por colisión.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float forwardSpeed = 8f;
    public float laneChangeSpeed = 10f;
    public float jumpForce = 7f;

    [Header("Carriles")]
    public float laneDistance = 3f;
    private int currentLane = 1; // 0 = izquierda, 1 = centro, 2 = derecha

    private Rigidbody rb;
    private bool isGrounded = true;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        HandleLaneInput();

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void HandleLaneInput()
    {
        if (Input.GetKeyDown(KeyCode.A) && currentLane > 0)
        {
            currentLane--;
        }

        if (Input.GetKeyDown(KeyCode.D) && currentLane < 2)
        {
            currentLane++;
        }
    }

    void MovePlayer()
    {
        float targetX = (currentLane - 1) * laneDistance;

        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );

        Vector3 newPosition = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            laneChangeSpeed * Time.fixedDeltaTime
        );

        rb.velocity = new Vector3(
            0f,
            rb.velocity.y,
            forwardSpeed
        );

        rb.MovePosition(new Vector3(
            newPosition.x,
            transform.position.y,
            transform.position.z
        ));
    }

    void Jump()
    {
        rb.velocity = new Vector3(
            rb.velocity.x,
            0f,
            rb.velocity.z
        );

        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        isGrounded = false;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if (
    collision.gameObject.CompareTag("Enemy") ||
    collision.gameObject.CompareTag("Obstacle")
)
        {
            GameManager gameManager = FindObjectOfType<GameManager>();

            if (gameManager != null)
            {
                gameManager.GameOver();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            CoinManager coinManager = FindObjectOfType<CoinManager>();

            if (coinManager != null)
            {
                coinManager.AddCoin();
            }

            Destroy(other.gameObject);
        }
    }
}