using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class manageUI : MonoBehaviour
{
    string healthInfo;
    bool paused;

    InputHandler playerHandler;
    UI_InputHander UIHandler;
    TextMeshProUGUI HealthUI;

    GameObject PauseCanvas;
    GameObject PauseUI;
    GameObject player;

    Button[] buttons;

     


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void Start()
    {
        HealthUI = GameObject.Find("GameUI").GetComponentInChildren<TextMeshProUGUI>();
        playerHandler = GameObject.FindWithTag("Player").GetComponent<InputHandler>();
        UIHandler = GetComponent<UI_InputHander>();

        PauseCanvas = GameObject.Find("PauseUI");
        player = GameObject.FindWithTag("Player");

        buttons = PauseCanvas.GetComponentsInChildren<Button>();
        PauseCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        healthInfo = $"Health: {GameManager.Instance.PlayerHealth}";
        HealthUI.text = healthInfo;

        if (playerHandler.pauseInput)
        {
            Pause();
        }

        if (UIHandler.pauseInput)
        {
            Unpause();
        }
    }

    void Pause()
    {
        playerHandler.pauseInput = false;

        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        player.GetComponent<PlayerMovement>().enabled = false;
        player.GetComponent<Rigidbody>().isKinematic = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        PauseCanvas.SetActive(true);

        buttons[0].onClick.AddListener(() => Unpause());
        buttons[1].onClick.AddListener(() => {SceneManager.LoadScene(SceneManager.GetActiveScene().name); Unpause();});
        buttons[2].onClick.AddListener(() => { SceneManager.LoadScene("MainMenu"); });

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;


        Debug.Log("PAUSED");

        paused = true;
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

        paused = false;
    }


}
