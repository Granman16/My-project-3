using UnityEngine;
using UnityEngine.WSA;

public class moveObjectbyTrigger : MonoBehaviour
{
    Rigidbody rb;
    Vector3 positionalOffset;
    Vector3 offsetPosition;
    Vector3 initialPosition;


    float animationTime = 4f;
    bool eventActive;
    bool trigger = false;

    public void Trigger()
    {
        eventActive = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        initialPosition = transform.position;
        positionalOffset = new Vector3(0f, -10f, 0f);
        offsetPosition = initialPosition + positionalOffset;
        transform.position = offsetPosition;

        eventActive = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (eventActive)
        {
            rb.linearVelocity = (-positionalOffset) / animationTime;
            if (transform.position.y >= initialPosition.y)
            {
                eventActive = false;
                rb.linearVelocity = new Vector3(0, 0, 0);
                transform.position = initialPosition;
            }
        }
    }
}
