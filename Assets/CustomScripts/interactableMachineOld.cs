using System;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class interactableMachineOld : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler handler;
        
    Collider presentCollider;
    
    TextMeshProUGUI popUp;
    [SerializeField] string popUpText;

    [SerializeField] bool hasUI;

    [SerializeField] Interactable_generic[] subjects;
    [SerializeField] bool[] locks;

    ComputerUIControl computerUIControl = null;

    ComputerAction[] computerActions;

    Action[] buttonActions;
    [SerializeField] string[] messages;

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
        buttonActions = new Action[subjects.Length + 1];


        popUp = GameObject.Find("PopUpUI").GetComponentInChildren<TextMeshProUGUI>();

        Debug.Log("Text:" + popUp);
        popUp.enabled = false;


        for (int i = 0; i < subjects.Length; i++)
        {
            if (i < locks.Length && locks[i] == false)
            {
                int delegateIndex = i;
                buttonActions[delegateIndex] = subjects[i].RequestAction;
            }
            else
            {
                int delegateIndex = i;
                buttonActions[delegateIndex] = () =>
                {
                    if (GameManager.Instance.checkInventory("KeyCard1")) { subjects[delegateIndex].RequestAction(); }
                    else if (!hasUI) { popUp.text = "You need a Keycard to do this!"; }
                    else { }
                };
            }
        }

        if (hasUI)
        {
            buttonActions[subjects.Length] = ComputerUIControl.LoneInstance.CloseUI;
        }



    }

    void Update()
    {
        if (inProximity && handler.interactInput)
        {
            if (!hasUI) { subjects[0].RequestAction(); }
            else if (ComputerUIControl.LoneInstance.IsOpen == false)
            {
                Debug.Log("OPENING UI");

                ComputerUIControl.LoneInstance.OpenUI(buttonActions, messages);
            }

        }
    }
       
}


