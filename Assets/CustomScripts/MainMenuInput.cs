using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Globalization;


public class MainMenuHandler : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    static Button[] buttons;

    static bool UIMapOn = false;

    

    static void InitMenu(Action[] actions)
    {

        for (int i = 0; i < buttons.Length; i++)
        {
            int delIndex = i;
            buttons[delIndex].onClick.RemoveAllListeners();
            buttons[delIndex].onClick.AddListener(() => actions[delIndex]());
        }
    }

    static void InitLevel(string lvl)
    {
        if (UIMapOn)
        {
            InputSystem.actions.FindActionMap("UI").Disable();
            UIMapOn = false;
        }
        InputSystem.actions.FindActionMap("Player").Enable();
        
        SceneManager.LoadScene(lvl);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }


    void Awake()
    {
        UIMapOn = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        buttons = GetComponentsInChildren<Button>();

        InitMenu(Menu1);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame

    static Action[] Menu2 = new Action[]
    {
        () =>
        {
            InitLevel("level1");
        },
        () =>
        {
            InitLevel("level2");

        },
        () =>
        {
            InitLevel("level3");
        }

    };

    static Action[] Menu1 = new Action[]
    {
        () =>
        {
                InitLevel("level1");

        },
        () =>
        {
            InitMenu(Menu2);
        },
        () =>
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }

    };

}
