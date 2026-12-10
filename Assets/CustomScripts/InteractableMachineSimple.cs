using System;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class interactableMachineSimple : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    bool inProximity;
    InputHandler handler;

    Collider presentCollider;

    TextMeshProUGUI popUp;
    [SerializeField] string popUpText;

    [SerializeField] Interactable_generic[] subjects;
    [SerializeField] bool[] locks;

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

        popUp.enabled = false;

    }

    void Update()
    {
        if (inProximity && handler.interactInput)
        {
            foreach (Interactable_generic i in subjects)
            {
                i.RequestAction();
            }
        }
    }

}


