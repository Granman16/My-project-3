using System;
using Unity.VisualScripting;
using UnityEngine;

public class dangerousObject : MonoBehaviour
{
    [SerializeField] int damage;
    [SerializeField] bool isPerSecond;

    ControlVitals vitals;

    DiscreteClock clock;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    /*public void OnTriggerStay(Collider other)
    {

        if (!other.CompareTag("Player")) return;
            
        if (clock.trigger() && isPerSecond)
        {
            vitals.TakeDamage(damage);
        }

    }*/

    public void OnTriggerEnter(Collider other)
    {
        vitals = other.GetComponentInParent<ControlVitals>();


        if (!other.CompareTag("Player")) return;

        vitals.TakeDamage(damage);
        clock = new DiscreteClock(1f);
    }

}

