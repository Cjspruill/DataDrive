using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private InputSystem_Actions inputActions;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }

    public bool IsMouseLook =>
    inputActions.Player.Look.activeControl?.device is Mouse;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }


    public void ReadInput()
    {
        MoveInput = inputActions.Player.Move.ReadValue<Vector2>();
        LookInput = inputActions.Player.Look.ReadValue<Vector2>();
    }


    private void OnDisable()
    {
        inputActions.Player.Disable();

        MoveInput = Vector2.zero;
        LookInput = Vector2.zero;
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }
}
