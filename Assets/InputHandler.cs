using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    InputAction pushAction;

    InputAction interaction;

    public Vector2 MoveInput { get; private set; }
    public bool jumpInput;
    public bool interactInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        pushAction = InputSystem.actions.FindAction("Push");
        interaction = InputSystem.actions.FindAction("Interact");

        Debug.Log("Move enabled: " + moveAction.enabled);

    }

    // Update is called once per frame
    void Update()
    {
        MoveInput = moveAction.ReadValue<Vector2>();
        jumpInput = jumpAction.WasPressedThisFrame();

        MoveInput = moveAction.ReadValue<Vector2>();

        interactInput = interaction.WasPressedThisFrame();

        //Debug.Log("MoveInput: " + MoveInput);

    }
}
