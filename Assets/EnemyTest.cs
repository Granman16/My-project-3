using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.GraphicsBuffer;

public class EnemyTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float detectionRange;
    [SerializeField] float maxVelocity;
    [SerializeField] float acceleration;

    [SerializeField] GameObject target;

    Vector3 distance;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isTargetInRange())
        {
            setRotation();
        }
    }

    bool isTargetInRange()
    {
        distance = target.transform.position - rb.position;

        if (distance.magnitude > detectionRange) { return false; }
        else { return true; }
    }

    void setRotation()
    {
        Vector2 direction = new Vector2(distance.x, distance.z);
        direction.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));

        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, 36f));
    }

    
}
