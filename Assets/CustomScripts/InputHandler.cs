using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    InputAction moveAction;
    InputAction jumpAction;
    InputAction pushAction;

    InputAction interaction;

    InputAction pauseAction; 

    public Vector2 MoveInput { get; private set; }
    public bool jumpInput;
    public bool interactInput;
    public bool pauseInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        pushAction = InputSystem.actions.FindAction("Player/Push");
        interaction = InputSystem.actions.FindAction("Player/Interact");
        pauseAction = InputSystem.actions.FindAction("Player/Pause");
        

        Debug.Log("Move enabled: " + moveAction.enabled);

    }

    // Update is called once per frame
    void Update()
    {
        MoveInput = moveAction.ReadValue<Vector2>();
        jumpInput = jumpAction.WasPressedThisFrame();

        MoveInput = moveAction.ReadValue<Vector2>();

        interactInput = interaction.WasPressedThisFrame();
        pauseInput = pauseAction.WasPressedThisFrame();

        //Debug.Log("MoveInput: " + MoveInput);

        /*Debug.Log(
        $"Move action enabled: {moveAction.enabled}, " +
        $"Move input: {moveAction.ReadValue<Vector2>()}"
        );*/

    }
}
