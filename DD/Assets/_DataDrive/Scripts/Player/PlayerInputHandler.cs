using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public event Action OnLightAttack;
    public event Action OnHeavyAttack;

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
        inputActions.Player.Attack.performed += HandleLightAttack;
        inputActions.Player.HeavyAttack.performed += HandleHeavyAttack;

        inputActions.Player.Enable();
    }

    public void ReadInput()
    {
        MoveInput = inputActions.Player.Move.ReadValue<Vector2>();
        LookInput = inputActions.Player.Look.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        inputActions.Player.Attack.performed -= HandleLightAttack;
        inputActions.Player.HeavyAttack.performed -= HandleHeavyAttack;

        inputActions.Player.Disable();

        MoveInput = Vector2.zero;
        LookInput = Vector2.zero;
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void HandleLightAttack(InputAction.CallbackContext context)
    {
        OnLightAttack?.Invoke();
    }

    private void HandleHeavyAttack(InputAction.CallbackContext context)
    {
        OnHeavyAttack?.Invoke();
    }
}