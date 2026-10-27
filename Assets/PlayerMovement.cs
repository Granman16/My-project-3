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
        //if (Physics.Raycast(transform.position, Vector3.down, out hit, 2f))
        //{
            //Vector3 groundNormal = hit.normal;
        //}


        //deltaX = speed * direction.x * Time.fixedDeltaTime;
        //deltaZ = speed * direction.y * Time.fixedDeltaTime;


        //deltaY = -(hit.normal.x * deltaX + hit.normal.z * deltaZ) / hit.normal.y;


        //rb.linearVelocity = new Vector3(rb.linearVelocity.x, 10f, rb.linearVelocity.z);
        rb.linearVelocity = new Vector3(speed * direction.x, rb.linearVelocity.y + jumpForce, direction.y * speed * 0.6f); 



    }
}
