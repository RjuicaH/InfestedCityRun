using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float speed = 25f;
    public float lifeTime = 2f;
    public float enemyDetectionDistance = 2.5f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += Vector3.forward * speed * Time.deltaTime;

        DetectEnemyByTag();
    }

    void DetectEnemyByTag()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance <= enemyDetectionDistance)
            {
                Destroy(enemy);
                Destroy(gameObject);
                return;
            }
        }
    }

}