using UnityEngine;
using UnityEngine.InputSystem;

public class UI_InputHander : MonoBehaviour
{
    InputAction pauseAction;
    public bool pauseInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseAction = InputSystem.actions.FindAction("UI/Pause");
    }

    // Update is called once per frame
    void Update()
    {
        pauseInput = pauseAction.WasPressedThisFrame();
    }
}
