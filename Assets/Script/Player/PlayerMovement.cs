using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody rb;
    private IMovementCommandSource movementCommandSource;
    private Vector3 inputVector;

    [SerializeField] private float speed;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (movementCommandSource == null)
            movementCommandSource = GetComponent<IMovementCommandSource>();
    }

    void Update()
    {
        inputVector = new Vector3(movementCommandSource.ReadCommand().x, 0, movementCommandSource.ReadCommand().y);
    }

    private void FixedUpdate()
    {
        inputVector.Normalize();
        rb.MovePosition(rb.position + inputVector * speed * Time.fixedDeltaTime);
        
        if (inputVector != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(inputVector);
        }
    }
}
