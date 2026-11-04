using System;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class interactableMachine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler handler;
        
    Collider presentCollider;
    
    TextMeshProUGUI popUp;
    [SerializeField] string popUpText;

    [SerializeField] bool hasUI;

    [SerializeField] Interactable_generic[] subjects = new Interactable_generic[5];
    ComputerUIControl computerUIControl;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player detected!");


            inProximity = true;
            presentCollider = other;

            handler = other.GetComponentInParent<InputHandler>();
            popUp.text = popUpText;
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
            popUp.text = null;

        }
    }

    void Start()
    {
        popUp = GameObject.Find("PopUpUI").GetComponentInChildren<TextMeshProUGUI>();

        Debug.Log("Text:" + popUp);
        popUp.enabled = false;

        computerUIControl = GetComponentInParent<ComputerUIControl>();
    }

    void Update()
    {
        if (inProximity && handler.interactInput)
        {
            if (!hasUI) { subjects[0].EventActive(); }
            else if (computerUIControl.IsOpen == false)
            {
                Debug.Log("OPENING UI");

                computerUIControl.OpenUI(subjects);
                popUp.enabled = false;
            }

        }
    }
       
}

