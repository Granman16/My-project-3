using UnityEngine;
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

    public void OpenUI(Interactable_generic[] subjects)
    {        
        
        //player.GetComponent<ControlVitals>().enabled = false;
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        buttons = UICanvas.GetComponentsInChildren<Button>();

        buttons[0].onClick.AddListener(() => subjects[0].RequestAction());
        buttons[1].onClick.AddListener(() => CloseUI());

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

        Debug.Log("CLOSING UI");

    }

}
