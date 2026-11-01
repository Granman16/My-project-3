using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Collider playerCollider;
    float groundCheckDistance;

    [SerializeField] float speed = 4.0f;
    float verticalMovement = 0f;
    [SerializeField] float jumpforce = 0f;
    //float deltaY;
    //float deltaX;
    //float deltaZ;

    Rigidbody rb;
    InputHandler movementHandler;

    Vector2 direction;
    bool jumping;
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        movementHandler = GetComponent<InputHandler>();

        playerCollider = GetComponent<Collider>();

    }

    void Update()
    {
        if (jumping == false)
        { jumping = movementHandler.jumpInput; }
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        direction = movementHandler.MoveInput;

        if (jumping && isGrounded(playerCollider.transform, playerCollider.bounds.extents.y + 0.1f))
        {
            verticalMovement += jumpforce;
        }
        else { verticalMovement = 0; }
        jumping = false;



        rb.linearVelocity = new Vector3(speed * direction.x, rb.linearVelocity.y + verticalMovement, direction.y * speed * 0.6f);


        if (direction.sqrMagnitude > 0.7)
        {
            Quaternion targetRotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));

            rb.MoveRotation(targetRotation);
        }

        
    }

    bool isGrounded(Transform T, float dist)
    {
        bool grounded = false;
        RaycastHit hit;
        if (Physics.Raycast(T.position, Vector3.down, out hit, dist))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);
            grounded = angle <= 30;
        }

        return grounded;
    }
}
