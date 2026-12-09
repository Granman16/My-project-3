using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;


public class manageUI : MonoBehaviour
{
    string healthInfo;
    public bool paused;
    public bool isDead;

    InputHandler playerHandler;
    UI_InputHander UIHandler;
    TextMeshProUGUI HealthUI;

    GameObject PauseCanvas;
    GameObject DeathCanvas;
    GameObject player;

    GameObject currentCanvas;

    Button[] buttons;

    Action[] PauseActions;
    Action[] DeathActions;

    TextMeshProUGUI popUp;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        InputSystem.actions.FindActionMap("UI").Disable();
        InputSystem.actions.FindActionMap("Player").Enable();
        Debug.Log($"UNPAUSED: Player map enabled = " +
       InputSystem.actions.FindActionMap("Player").enabled);

        PauseActions = new Action[]
        {
            () => Unpause(),
            () => {SceneManager.LoadScene(SceneManager.GetActiveScene().name); Unpause();},
            () => { Unpause(); SceneManager.LoadScene("MainMenu");  }
        };

        DeathActions = new Action[]
        {

            () => { Unpause(); SceneManager.LoadScene("MainMenu"); },
            () => { Unpause(); SceneManager.LoadScene(SceneManager.GetActiveScene().name);  }
        };



        HealthUI = GameObject.Find("GameUI").GetComponentInChildren<TextMeshProUGUI>();
        playerHandler = GameObject.FindWithTag("Player").GetComponent<InputHandler>();
        UIHandler = GetComponent<UI_InputHander>();

        PauseCanvas = GameObject.Find("PauseUI");
        DeathCanvas = GameObject.Find("DeathUI");
        player = GameObject.FindWithTag("Player");
        popUp = GameObject.Find("PopUpUI").GetComponentInChildren<TextMeshProUGUI>();
        popUp.enabled = false;

        PauseCanvas.SetActive(false);
        DeathCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        healthInfo = $"Health: {GameManager.Instance.PlayerHealth}";
        HealthUI.text = healthInfo;

        if (playerHandler.pauseInput )
        {
            Pause(PauseCanvas, PauseActions);
            playerHandler.pauseInput = false;
        }

        if (UIHandler.pauseInput)
        {
            Unpause();
            UIHandler.pauseInput = false;
        }

        if (isDead && !paused)
        {
            Pause(DeathCanvas, DeathActions);
        }
    }

    void Pause(GameObject canvas, Action[] actions)
    {
        paused = true;

        currentCanvas = canvas;
        canvas.SetActive(true);

        buttons = canvas.GetComponentsInChildren<Button>();

        playerHandler.pauseInput = false;

        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();


        for (int i = 0; i < buttons.Length; i++)
        {
            if (i <  actions.Length)
            {
                int delegateIndex = i;
                buttons[i].onClick.AddListener(() => actions[delegateIndex]());
            }
            else { buttons[i].enabled = false; }
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        Debug.Log("PAUSED");

    }

    void Unpause()
    {
        if (isDead) { isDead = false; }

        Debug.Log("Before disabling UI");

        if (!paused) return;

        player.GetComponent<Rigidbody>().isKinematic = false;
        InputSystem.actions.FindActionMap("UI").Disable();

        Debug.Log("After disabling UI");


        InputSystem.actions.FindActionMap("Player").Enable();

        Debug.Log("Player map enabled");

        player.GetComponent<PlayerMovement>().enabled = true;

        foreach (Button b in buttons)
        {
            b.onClick.RemoveAllListeners();
            b.enabled = true;
        }

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        currentCanvas.SetActive(false);

        Debug.Log("UNPAUSED");

        paused = false;

        Debug.Log($"UNPAUSED: Player map enabled = " +
        InputSystem.actions.FindActionMap("Player").enabled);
    }


}
