using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private Transform player;

    private Vector3 offset;
    [SerializeField] private float smoothing;
    [SerializeField] private float deadZoneWidth;
    [SerializeField] private float deadZoneLength;

    private Vector3 followVelocity;

    private void Awake()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;

        offset = transform.position - player.position;

        Application.targetFrameRate = 60;
    }

    private void FixedUpdate()
    {
        Vector3 desiredPosition = player.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref followVelocity, smoothing, Mathf.Infinity, Time.deltaTime);
    }
}
