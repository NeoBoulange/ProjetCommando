using UnityEngine;
using UnityEngine.InputSystem;

public class GameStart : MonoBehaviour
{
    [SerializeField] private InputActionAsset IAA;
    private InputAction startAction;

    GameManager gameManager;

    private void Awake()
    {
        startAction = IAA.FindAction("Start");
        gameManager = GetComponent<GameManager>();
    }


    void Update()
    {
        if (startAction.IsPressed())
        {
            gameManager.ChangeGameState(GameManager.GameState.Playing);
        }
    }
}
