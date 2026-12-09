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

    // Slow zones (e.g. WaterZone) register here; the slowest one wins.
    readonly System.Collections.Generic.Dictionary<UnityEngine.Object, float> speedModifiers =
        new System.Collections.Generic.Dictionary<UnityEngine.Object, float>();

    public float SpeedMultiplier
    {
        get
        {
            float m = 1f;
            foreach (float v in speedModifiers.Values)
                m = Mathf.Min(m, v);
            return m;
        }
    }

    public void AddSpeedModifier(UnityEngine.Object source, float multiplier) => speedModifiers[source] = multiplier;
    public void RemoveSpeedModifier(UnityEngine.Object source) => speedModifiers.Remove(source);

    // Same idea for jumping. Values are JUMP HEIGHT multipliers (0.2 = 20% as high).
    readonly System.Collections.Generic.Dictionary<UnityEngine.Object, float> jumpModifiers =
        new System.Collections.Generic.Dictionary<UnityEngine.Object, float>();

    // Jump height grows with the square of jump speed, so scale the jump
    // speed by the square root to get the requested height.
    float JumpVelocityMultiplier
    {
        get
        {
            float h = 1f;
            foreach (float v in jumpModifiers.Values)
                h = Mathf.Min(h, v);
            return Mathf.Sqrt(Mathf.Max(h, 0f));
        }
    }

    public void AddJumpModifier(UnityEngine.Object source, float heightMultiplier) => jumpModifiers[source] = heightMultiplier;
    public void RemoveJumpModifier(UnityEngine.Object source) => jumpModifiers.Remove(source);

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
                verticalMovement += jumpforce * JumpVelocityMultiplier;
                jpresses++;
            }
            else { verticalMovement = 0; }
            jumpRequest = false;
        }

        if (doubleJumpEnabled)
        {
            if (jumpRequest && jpresses < 1)
            {
                verticalMovement += jumpforce * JumpVelocityMultiplier;
                jpresses++;
            }
            else if (jumpRequest && jpresses < 2)
            {
                if (direction.x > 0.7)
                { xJump += 2.4f * JumpVelocityMultiplier; }
                if (direction.x < -0.7)
                { xJump -= 2.4f * JumpVelocityMultiplier; }

                if (direction.y > 0.7)
                {
                    zJump += 2.4f * JumpVelocityMultiplier;
                }
                if (direction.y < -0.7)
                { zJump -= 2.4f * JumpVelocityMultiplier; }
            }
            else { verticalMovement = 0; }
            jumpRequest = false;
        }


        float moveSpeed = speed * SpeedMultiplier;
        rb.linearVelocity = new Vector3(moveSpeed * direction.x + xJump, rb.linearVelocity.y + verticalMovement, direction.y * moveSpeed * 0.6f + zJump);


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
        // Ignore trigger colliders (water, jumpscare, portals) so they don't count as ground.
        if (Physics.Raycast(T.position, Vector3.down, out hit, dist, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            float angle = Vector3.Angle(hit.normal, Vector3.up);
            grounded = angle <= 30;
        }

        return grounded;
    }
}
