using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ComputerUIControl : MonoBehaviour
{
    GameObject player;
    static GameObject UICanvas;

    Button[] buttons;

    InputHandler UIHandler;
    private void Awake()
    {
        /*player = GameObject.FindWithTag("Player");
         if (UICanvas == null)
         {
            Debug.Log("null CUI Canvas");
             UICanvas = GameObject.Find("ComputerUI");
             //UICanvas.SetActive(false);

         }*/

        Debug.Log($"Awake called by {gameObject.name}");

        player = GameObject.FindWithTag("Player");

        Debug.Log($"UICanvas before lookup: {UICanvas}");

        if (UICanvas == null)
        {
            UICanvas = GameObject.Find("ComputerUI");

            Debug.Log($"UICanvas after lookup: {UICanvas}");

            if (UICanvas == null)
            {
                Debug.LogError(
                    $"ComputerUI not found by {gameObject.name}"
                );
                return;
            }

            UICanvas.SetActive(false);
        }



        Debug.Log($"Initialization complete: {gameObject.name}");
    }

    public void OpenUI()
    {
        //machine.machineHandler
    }

    public bool IsOpen {  get; private set; }

    public void OpenUI(Action[] buttonfunctions, string[] messages)
    {
        buttons = UICanvas.GetComponentsInChildren<Button>();

        //player.GetComponent<ControlVitals>().enabled = false;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();


        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < messages.Length && i < buttonfunctions.Length)
            {
                buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = messages[i];

                Action action = buttonfunctions[i];
                buttons[i].onClick.AddListener(() => action());
            }
            else
            {
                buttons[i].gameObject.SetActive(false);
            }
         
        }

        IsOpen = true;
        UICanvas.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    public void CloseUI()
    {
        //player.GetComponent <ControlVitals>().enabled = true;
        player.GetComponent<Rigidbody>().isKinematic = false;
        InputSystem.actions.FindActionMap("UI").Disable();
        InputSystem.actions.FindActionMap("Player").Enable();
        player.GetComponent<PlayerMovement>().enabled = true;
        //player.GetComponent<InputHandler>().interactInput = false;

        UICanvas.SetActive(false);
        IsOpen = false;

        Cursor.visible= false;
        Cursor.lockState= CursorLockMode.Locked;

        foreach (Button b in buttons)
        {
            b.onClick.RemoveAllListeners();
            b.gameObject.SetActive(true);
        }

        Debug.Log("CLOSING UI");

    }

}
