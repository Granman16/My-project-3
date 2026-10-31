using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class interactableMachine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler machineHandler;
    Collider presentCollider;
    TextMeshProUGUI popUp;

    [SerializeField] moveObjectbyTrigger subject;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected!");


            inProximity = true;
            presentCollider = other;
            machineHandler = other.GetComponentInParent<InputHandler>();
            if (popUp == null) { Debug.Log("no popup available"); }
            popUp.enabled = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            inProximity = false;
            presentCollider = null;
            popUp.enabled = false;
        }
    }

    void Start()
    {
        popUp = GetComponentInChildren<TextMeshProUGUI>(true);
        popUp.enabled = false;

    }

    void Update()
    {
        if (inProximity && machineHandler.interactInput)
        {
            subject.EvenActive();
        }
    }
       
}

