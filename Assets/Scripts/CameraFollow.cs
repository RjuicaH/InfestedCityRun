using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public Vector3 offset = new Vector3(0f, 6f, -8f);

    void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 targetPosition = new Vector3(
            0f,
            player.position.y + offset.y,
            player.position.z + offset.z
        );

        transform.position = targetPosition;

        transform.LookAt(player);
    }
}