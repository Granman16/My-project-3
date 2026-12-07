using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class CompTrigger : Interactable_generic
{
    [SerializeField] static bool ActiveOnStart;
    EnemyController controller;
    //Collider collider;
    SkinnedMeshRenderer[] meshSet;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void RequestAction()
    {
        EventActive();

    }

    public override void EventActive()
    {
        Debug.Log("Zombie activation requested");

        if (ActiveOnStart == false)
        {
            foreach (SkinnedMeshRenderer mr in meshSet)
            {
                mr.enabled = true;
            }

            //collider.enabled = true;
            controller.enabled = true;
            gameObject.GetComponent<EnemyController>().GetComponent<LODGroup>().ForceLOD(0);



            Debug.Log("Zombie activation complete");
            requestAction = false;

        }
    }
    public void Start()
    {
        controller = this.gameObject.GetComponent<EnemyController>();
        //collider = this.gameObject.GetComponent<Collider>();
        meshSet = this.gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
        Debug.Log("Mesh count: " + meshSet.Length);

        foreach (SkinnedMeshRenderer mr in meshSet)
        {
            mr.enabled = ActiveOnStart;

        }
        //collider.enabled= ActiveOnStart;
        controller.enabled = ActiveOnStart;
    }
}
