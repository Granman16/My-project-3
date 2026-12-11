using UnityEngine;

public class DemoCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float rotationSpeed = 5f;

    void LateUpdate()
    {
        transform.RotateAround(
            target.position,
            Vector3.up,
            rotationSpeed * Time.deltaTime
        );

        transform.LookAt(target.position);
    }
}