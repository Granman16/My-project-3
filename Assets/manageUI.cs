using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class manageUI : MonoBehaviour
{
    string healthInfo;

    InputHandler handler;
    TextMeshProUGUI HealthUI;

    GameObject PauseCanvas;
    GameObject player;

    Button[] buttons;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        HealthUI = GetComponentInChildren<TextMeshProUGUI>();
        handler = GameObject.FindWithTag("Player").GetComponent<InputHandler>();

        PauseCanvas = GameObject.Find("PauseUI");
        player = GameObject.FindWithTag("Player");
        PauseCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        healthInfo = $"Health: {GameManager.Instance.PlayerHealth}";
        HealthUI.text = healthInfo;

        if (handler.pauseInput)
        {
            Pause();
        }
    }

    void Pause()
    {
        handler.pauseInput = false;

        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        buttons = PauseCanvas.GetComponentsInChildren<Button>();

        buttons[0].onClick.AddListener(() => Unpause());

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        PauseCanvas.SetActive(true);

        Debug.Log("PAUSED");
    }

    void Unpause()
    {
        player.GetComponent<Rigidbody>().isKinematic = false;
        InputSystem.actions.FindActionMap("UI").Disable();
        InputSystem.actions.FindActionMap("Player").Enable();
        player.GetComponent<PlayerMovement>().enabled = true;

        foreach (Button b in buttons)
        {
            b.onClick.RemoveAllListeners();
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        PauseCanvas.SetActive(false);

        Debug.Log("UNPAUSED");
    }


}
