using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.WSA;
using static UnityEngine.GraphicsBuffer;

public class TransformableObject : Interactable_generic
{
    Rigidbody rb;
    [SerializeField] protected Vector3 positionalOffset;
    protected Vector3 position2;
    protected Vector3 position1;
    bool lastPositionIsOne;
    float speed;


    [SerializeField] protected float animationTime;
    [SerializeField] protected bool eventActive = false;
    [SerializeField] protected bool startAtP2;
    [SerializeField] protected bool discreteMovement;

    public override void EventActive()
    {
        //
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        rb = GetComponent<Rigidbody>();

        position1 = transform.position;
        position2 = position1 + positionalOffset;

        if (startAtP2)
        {
            transform.position = position2;
            lastPositionIsOne = false;
        }
        else
        {
            lastPositionIsOne = true;
        }

    }

    // Update is called once per frame
    protected virtual void FixedUpdate()
    {
        if(!eventActive && requestAction)
        { eventActive = true; requestAction = false; Debug.Log("EVENT START"); }

        /*
        else if (eventActive && lastPositionIsOne)
        {
            Debug.Log("Event Active, First transformation in progress.");
            rb.linearVelocity = (position2 - position1) / animationTime;
            Debug.Log($"Velocity Check: {rb.linearVelocity}");

            if (Vector3.Distance(transform.position, position2) < 0.1f)

            {
                rb.linearVelocity = Vector3.zero;
                transform.position = position2;
                //lastPosition = position2;
                lastPositionIsOne = false;

                if (requestAction || discreteMovement)
                { eventActive = false; requestAction = false; Debug.Log("EVENT END, CONDITIONAL1");
                    Debug.Log( $"requestAction: {requestAction}, eventActive: {eventActive}");
                }
            }*/

        else if (eventActive && lastPositionIsOne)
        {
            speed = (position2 - position1).magnitude * Time.fixedDeltaTime / animationTime;
            rb.position = Vector3.MoveTowards(rb.position, position2, speed);

            if (transform.position == position2)
            {
                lastPositionIsOne= false;

                if (requestAction || discreteMovement)
                {
                    eventActive = false; requestAction = false; Debug.Log("EVENT END, CONDITIONAL1");
                    Debug.Log($"requestAction: {requestAction}, eventActive: {eventActive}");
                }
            }
        }

        else if (eventActive && !lastPositionIsOne)
        {
            speed = (position1 - position2).magnitude * Time.fixedDeltaTime / animationTime;
            rb.position = Vector3.MoveTowards(transform.position, position1, speed);

            //Debug.Log($"FixedTime interval {Time.fixedDeltaTime}");

            if (transform.position == position1)
            {
                lastPositionIsOne = true;

                if (requestAction || discreteMovement)
                {
                    eventActive = false; requestAction = false; //Debug.Log("EVENT END, CONDITIONAL1");
                    //Debug.Log($"requestAction: {requestAction}, eventActive: {eventActive}");
                }
            }

        }

    }
}
