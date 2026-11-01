using Unity.VisualScripting;
using UnityEngine;

public class dangerousObject : MonoBehaviour
{
    [SerializeField] float DPS;

    DiscreteClock clock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        clock.Initialize(10f);
    }


    
    public void OnTriggerStay(Collider other)
    {
        
    }
    
}
