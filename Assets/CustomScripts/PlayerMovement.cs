using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    float speed = 4.0f;
    float jumpForce = 0;
    //float deltaY;
    //float deltaX;
    //float deltaZ;

    Rigidbody rb;
    InputHandler movementHandler;
    InputHandler jumpHandler;
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        movementHandler = GetComponent<InputHandler>();
        jumpHandler = GetComponent<InputHandler>();
        Quaternion currentRotation = rb.rotation;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //RaycastHit hit;
        Vector2 direction = movementHandler.MoveInput;
        bool jumping = movementHandler.jumpInput;
        
        if (jumping)
        {
            jumpForce = 10f;
        }
        else { jumpForce = 0; }
       
        rb.linearVelocity = new Vector3(speed * direction.x, rb.linearVelocity.y + jumpForce, direction.y * speed * 0.6f);


        if (direction.sqrMagnitude > 0.7)
        {
            Quaternion targetRotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));

            rb.MoveRotation(targetRotation);
        }
    }
}
