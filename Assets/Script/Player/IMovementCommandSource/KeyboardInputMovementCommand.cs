using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInputMovementCommand : MonoBehaviour, IMovementCommandSource
{
    [SerializeField] private InputActionAsset IAA;
    private InputAction moveAction;

    private void Awake()
    {
        moveAction = IAA.FindAction("Move");
    }

    public Vector2 ReadCommand()
    {
        return moveAction.ReadValue<Vector2>();
    }
}
