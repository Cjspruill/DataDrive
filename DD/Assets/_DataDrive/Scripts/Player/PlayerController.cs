
using UnityEngine;

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(PlayerInputHandler))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(PlayerCamera))]
[RequireComponent(typeof(PlayerAnimation))]
public class PlayerController : MonoBehaviour
{
    public PlayerInputHandler InputHandler { get; private set; }
    public PlayerMovement Movement { get; private set; }
    public PlayerCamera Camera { get; private set; }
    public PlayerAnimation Animation { get; private set; }

    public bool CanMove { get; private set; } = true;
    public bool CanLook { get; private set; } = true;

    private void Awake()
    {
        InputHandler = GetComponent<PlayerInputHandler>();
        Movement = GetComponent<PlayerMovement>();
        Camera = GetComponent<PlayerCamera>();
        Animation = GetComponent<PlayerAnimation>();
    }


    private void Update()
    {
        float deltaTime = Time.deltaTime;

        InputHandler.ReadInput();

        if (CanLook)
        {
            Camera.TickRotation(deltaTime);
        }

        Movement.TickMovement(deltaTime, CanMove);
        Animation.TickAnimation(deltaTime);
    }


    private void LateUpdate()
    {
        Camera.SyncTarget();
    }

    public void SetMovementEnabled(bool value)
    {
        CanMove = value;
    }

    public void SetLookEnabled(bool value)
    {
        CanLook = value;
    }
}
