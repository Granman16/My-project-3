using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ComputerUIControl : MonoBehaviour
{
    GameObject player;
    GameObject UICanvas;

    Button[] buttons;

    InputHandler UIHandler;
    private void Awake()
    {
        player = GameObject.FindWithTag("Player");
        UICanvas = GameObject.Find("ComputerUI");
        UICanvas.SetActive(false);
    }

    public void OpenUI()
    {
        //machine.machineHandler
    }

    public bool IsOpen {  get; private set; }

    public void OpenUI(Interactable_generic[] subjects)
    {        
        
        player.GetComponent<ControlVitals>().enabled = false;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();

        buttons = UICanvas.GetComponentsInChildren<Button>();

        buttons[0].onClick.AddListener(() => subjects[0].EventActive());
        buttons[1].onClick.AddListener(() => CloseUI());

        IsOpen = true;
        UICanvas.SetActive(true);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame
    public void CloseUI()
    {
        player.GetComponent <ControlVitals>().enabled = true;
        player.GetComponent<Rigidbody>().isKinematic = false;
        InputSystem.actions.FindActionMap("Player").Enable();
        player.GetComponent<PlayerMovement>().enabled = true;
        //player.GetComponent<InputHandler>().interactInput = false;

        UICanvas.SetActive(false);
        IsOpen = false;

        Cursor.visible= false;
        Cursor.lockState= CursorLockMode.Locked;

        Debug.Log("CLOSING UI");

    }

}
