using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Permite al jugador disparar proyectiles al presionar F.
/// </summary>
public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;

    public AudioClip shootSound;

    public float fireRate = 0.5f;

    private float nextFireTime = 0f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextFireTime)
        {
            Shoot();

            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );

        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound, 0.2f);
        }
    }
}