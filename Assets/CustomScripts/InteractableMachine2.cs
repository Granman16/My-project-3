using System;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class interactableMachine2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler handler;
        
    Collider presentCollider;

    
    TextMeshProUGUI popUp;
    [SerializeField] string popUpText;

    [SerializeField] bool hasUI;

    [SerializeField] ComputerAction[] Acts;
    [SerializeField] ComputerAction[] SecondaryActs;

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
        Debug.Log("Acts Length:" + Acts.Length);


        for (int i = 0; i < Acts.Length; i++)
        {
            int delegateIndex = i;

            Acts[delegateIndex].Initialize();

            if (Acts[i].isLocked == true)
            {
                Acts[delegateIndex].conditional = (() => GameManager.Instance.checkInventory("KeyCard1"));
            }

            if (Acts[i].failMsg == "SECONDWINDOW")
            {
                Acts[delegateIndex].purpose = () =>
                {

                    //ComputerUIControl.LoneInstance.CloseUI();
                    //ComputerUIControl.LoneInstance.OpenUI(SecondaryActs, Acts[delegateIndex].successMsg);
                    ComputerUIControl.LoneInstance.SwitchUI(SecondaryActs, Acts[delegateIndex].successMsg);
                };
            }


            //Debug.Log("Exit button Message: " + Acts[2].buttonMsg);
            Debug.Log("i button message: " + Acts[i].buttonMsg);

            if (Acts[i].buttonMsg == "Exit System")
            {
                Debug.Log("Delegate Test: " + Acts[delegateIndex].purpose.Method.Name);

                Acts[delegateIndex].purpose = ComputerUIControl.LoneInstance.CloseUI;
            }

        }


        //Acts[Acts.Length - 1].purpose = ComputerUIControl.LoneInstance.CloseUI;
        //Acts[Acts.Length - 1].buttonMsg = "Exit System";


        if (SecondaryActs.Length != 0)
        {
            SecondaryActs[SecondaryActs.Length - 1].purpose = (() =>
            {
                //ComputerUIControl.LoneInstance.CloseUI();
                //ComputerUIControl.LoneInstance.OpenUI(Acts);
                ComputerUIControl.LoneInstance.SwitchUI(Acts);
            });
            SecondaryActs[SecondaryActs.Length - 1].buttonMsg = "Return to Main";
        }
    }

    void Update()
    {
        if (inProximity && handler.interactInput)
        {
            if (ComputerUIControl.LoneInstance.IsOpen == false)
            {
                Debug.Log("OPENING UI");

                ComputerUIControl.LoneInstance.OpenUI(Acts);
            }

        }
    }
       
}



