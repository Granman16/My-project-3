using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class interactableMachine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler machineHandler;
    Collider presentCollider;
    
    TextMeshProUGUI popUp;
    [SerializeField] string popUpText;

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
        popUp = GameObject.Find("PopUpUI").GetComponentInChildren<TextMeshProUGUI>();
        popUp.text = popUpText;
        Debug.Log("Text:" + popUp);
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

