using UnityEngine;

public class Rotate : MonoBehaviour
{

    Rigidbody rb;
    float rotationSpeed = 270f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        {
            Vector3 direction = new Vector3(
                rb.linearVelocity.x ,
                0f,
                rb.linearVelocity.z
            );   //vector pointing in direction of movement.

           // if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);

                Quaternion newRotation = Quaternion.RotateTowards(
                    rb.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime * 100f
                );

                rb.MoveRotation(newRotation);
            }
        }
    }
}

