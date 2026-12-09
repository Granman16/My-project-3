using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Globalization;
using Unity.VisualScripting;
using TMPro;


public class MainMenuHandler : MonoBehaviour {
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    static MainMenuHandler Instance = null;

    static Button[] buttons;

    Action[] Actions_1;
    Action[] Actions_2;

    [SerializeField] ButtonAction[] Menu_1;
    [SerializeField] ButtonAction[] Menu_2;


    static bool UIMapOn = false;

    

    static void InitMenu(ButtonAction[] actions)
    {

        for (int i = 0; i < buttons.Length; i++)
        {
            int delIndex = i;
            buttons[delIndex].onClick.RemoveAllListeners();
            buttons[delIndex].onClick.AddListener(() => actions[delIndex].purpose());

            buttons[delIndex].GetComponentInChildren<TextMeshProUGUI>().text = actions[delIndex].buttonMsg;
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

        if (Instance == null)
        {
            Instance = this;
        }
        else return;

        UIMapOn = true;
        InputSystem.actions.FindActionMap("Player").Disable();
        InputSystem.actions.FindActionMap("UI").Enable();

        buttons = GetComponentsInChildren<Button>();

        InitActions();
        InitMenus();

        InitMenu(Menu_1);

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // Update is called once per frame

    void InitActions()
    {
        Actions_2 = new Action[]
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

        Actions_1 = new Action[]
        {
        () =>
        {
             InitLevel("level1");

        },
        () =>
        {
            InitMenu(Menu_2);
        },
        () =>
        {
            UnityEditor.EditorApplication.isPlaying = false;
        }

        };


    }

    void InitMenus()
    {
        if (Actions_1.Length != Menu_1.Length || Actions_2.Length != Menu_2.Length)
        { Debug.Log("ERROR: Action Lists and Menus must be of equal length"); return; }

        int delIndex;

        for (int i = 0; i < Actions_1.Length; i++)
        {
            delIndex = i;
            Menu_1[delIndex].purpose = Actions_1[delIndex];
        }

        for (int i = 0; i < Actions_2.Length; i++)
        {
            delIndex=i;
            Menu_2[delIndex].purpose = Actions_2[delIndex];
        }
    }

}
