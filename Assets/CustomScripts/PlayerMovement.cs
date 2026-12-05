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
    bool airborne = false;
    bool jumpRequest = false;
    int jpresses = 0;

    float xJump = 0f;
    float zJump = 0f;

    [SerializeField] bool doubleJumpEnabled = false;
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        movementHandler = GetComponent<InputHandler>();

        playerCollider = GetComponent<Collider>();

    }

    void Update()
    {
        if (jumpRequest == false)
        { jumpRequest = movementHandler.jumpInput; }
    }


    // Update is called once per frame
    void FixedUpdate()
    {
        direction = movementHandler.MoveInput;


        if (!isGrounded(playerCollider.transform, playerCollider.bounds.extents.y + 0.01f))
        {
            airborne = true;
        }
        else if (isGrounded(playerCollider.transform, playerCollider.bounds.extents.y + 0.01f) && airborne)
        {
            airborne = false;
            jpresses = 0;
            xJump = 0f;
            zJump = 0f;
        }


        //Debug.Log($"Jump press count: {jpresses}");

        if (!doubleJumpEnabled)
        {

            if (jumpRequest && isGrounded(playerCollider.transform, playerCollider.bounds.extents.y + 0.1f))
            {
                verticalMovement += jumpforce;
                jpresses++;
            }
            else { verticalMovement = 0; }
            jumpRequest = false;
        }

        if (doubleJumpEnabled)
        {
            if (jumpRequest && jpresses < 1)
            {
                verticalMovement += jumpforce;
                jpresses++;
            }
            else if (jumpRequest && jpresses < 2)
            {
                if (direction.x > 0.7)
                { xJump += 2.4f; }
                if (direction.x < -0.7)
                { xJump -= 2.4f; }

                if (direction.y > 0.7)
                {
                    zJump += 2.4f;
                }
                if (direction.y < -0.7)
                { zJump -= 2.4f; }
            }
            else { verticalMovement = 0; }
            jumpRequest = false;
        }


        rb.linearVelocity = new Vector3(speed * direction.x + xJump, rb.linearVelocity.y + verticalMovement, direction.y * speed * 0.6f + zJump);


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
