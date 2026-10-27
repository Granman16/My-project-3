using UnityEngine;

public class CamFollow2 : MonoBehaviour
{
    public Transform target;

    public Vector3 offset = new Vector3(0, 2f, -3);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        transform.position = target.position + offset;
    }
}
