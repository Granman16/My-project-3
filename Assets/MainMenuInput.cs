using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuHandler : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Button[] buttons;
    void Awake()
    {
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();
        buttons = GetComponentsInChildren<Button>();

        buttons[0].onClick.AddListener(() =>
        {
            InputSystem.actions.FindActionMap("Player").Enable();
            SceneManager.LoadScene("level1"); 
        });
    }

    // Update is called once per frame
   
}
