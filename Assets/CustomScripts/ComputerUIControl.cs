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

    Action ExitScript;
    Button[] buttons;
    public static ComputerUIControl LoneInstance = null;

    InputHandler UIHandler;
    [SerializeField] private TextMeshProUGUI printOut;

    private void Awake()
    {

        if (LoneInstance != null && this != LoneInstance)
        {
            Destroy(this.gameObject);
            return;
        }

        LoneInstance = this;


        player = GameObject.FindWithTag("Player");


        if (UICanvas == null)
        {
            UICanvas = GameObject.Find("ComputerUI 1");

            Debug.Log($"UICanvas after lookup: {UICanvas}");

            if (UICanvas == null)
            {
                Debug.LogError(
                    $"ComputerUI not found by {gameObject.name}"
                );
                return;
            }

            UICanvas.SetActive(false);

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

    }

    public void addExitEvent(Action function)
    {
        ExitScript += function;
        Debug.Log("TEST: Exit Event Added");
    }


    public bool IsOpen { get; private set; }

    // Writes a line to the terminal screen (e.g. "You need a Keycard to do this!").
    public void ShowMessage(string message)
    {
        if (printOut != null)
            printOut.text = message;
    }

    public void OpenUI(ComputerAction[] Acts)
    {
        buttons = UICanvas.GetComponentsInChildren<Button>();
        Debug.Log("Buttons array size: " + buttons.Length);
        printOut.text = "System Active";

        Debug.Log("Canvas activeSelf: " + UICanvas.activeSelf);
        Debug.Log("Canvas activeInHierarchy: " + UICanvas.activeInHierarchy);

        //player.GetComponent<ControlVitals>().enabled = false;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < Acts.Length)
            {
                int indexHolder = i;
                buttons[indexHolder].GetComponentInChildren<TextMeshProUGUI>().text = Acts[indexHolder].buttonMsg;

                buttons[indexHolder].onClick.AddListener(() =>
                {
                    printOut.text = Acts[indexHolder].PressActionButton();
                                       
                }
                );
            }
            else
            {
                buttons[i].gameObject.SetActive(false);
            }

        }

        IsOpen = true;
        UICanvas.SetActive(true);

        if (Cursor.visible == false)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }

    }

    public void OpenUI(ComputerAction[] Acts, string message)
    {
        OpenUI(Acts);
        printOut.text = message;
    }

    public void OpenUI(Action[] buttonfunctions, string[] messages)
    {
        buttons = UICanvas.GetComponentsInChildren<Button>();
        printOut.text = "System Active";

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

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        foreach (Button b in buttons)
        {
            b.onClick.RemoveAllListeners();
            b.gameObject.SetActive(true);
        }

        Debug.Log("CLOSING UI");

        if (ExitScript  != null)
        {
            ExitScript();
            ExitScript = null;
        }

    }


    public void SwitchUI(ComputerAction[] newActs, string message = "System Active")
    {
        if (!IsOpen) return;

        printOut.text = message;


        for (int i = 0; i < buttons.Length; i++)
        {
            int indexHolder = i;

            buttons[i].gameObject.SetActive(true);
            buttons[i].onClick.RemoveAllListeners();

            if (i < newActs.Length)
            {
                buttons[i].onClick.AddListener(() =>
                {
                    printOut.text = newActs[indexHolder].PressActionButton();
                });
                buttons[i].GetComponentInChildren<TextMeshProUGUI>().text = newActs[i].buttonMsg;
            }
            else
            {
                buttons[i].gameObject.SetActive(false);
            }
            
        }
    }
}