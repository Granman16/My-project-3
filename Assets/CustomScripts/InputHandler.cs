using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    InputAction pushAction;
    InputAction inputAction;

    public Vector2 MoveInput { get; private set; }
    public bool jumpInput;
    public bool interactInput { get; private set; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        pushAction = InputSystem.actions.FindAction("Push");
        inputAction = InputSystem.actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        MoveInput = moveAction.ReadValue<Vector2>();
        jumpInput = jumpAction.WasPressedThisFrame();
        interactInput = inputAction.WasPressedThisFrame();

    }
}
