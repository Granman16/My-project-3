using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    InputAction pushAction;

    public Vector2 MoveInput { get; private set; }
    public bool jumpInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        pushAction = InputSystem.actions.FindAction("Push");

        Debug.Log("Move enabled: " + moveAction.enabled);

    }

    // Update is called once per frame
    void Update()
    {
        MoveInput = moveAction.ReadValue<Vector2>();
        jumpInput = jumpAction.WasPressedThisFrame();

        MoveInput = moveAction.ReadValue<Vector2>();

        //Debug.Log("MoveInput: " + MoveInput);

    }
}
