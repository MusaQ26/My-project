
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;

    public float distance = 6f;
    public float height = 3f;
    public float smoothSpeed = 8f;

    void LateUpdate()
    {
        if (player == null) return;

        Vector3 targetPosition =
            player.position
            + player.forward * distance
            + Vector3.up * height;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        transform.LookAt(
            player.position + Vector3.up * 1.5f
        );
    }
}
