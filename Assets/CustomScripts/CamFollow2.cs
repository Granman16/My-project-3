using UnityEngine;

public class CamFollow2 : MonoBehaviour
{
    public Transform target;

    public Vector3 posOffset = new Vector3(0, 2f, -3);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;


        float xAngle = Mathf.Atan2(posOffset.y, -posOffset.z) * Mathf.Rad2Deg;
        float yAngle = Mathf.Atan2(posOffset.x, -posOffset.z) * Mathf.Rad2Deg;

        transform.position = target.position + posOffset;
        
        transform.rotation = Quaternion.Euler(new Vector3(xAngle, yAngle, 0));
    }
}
