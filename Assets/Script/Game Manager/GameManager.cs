using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState { Start, Playing, Victory, Defeat};

    public GameState gameState;
    [SerializeField] private GameObjective[] objectives;

    private void Awake()
    {
        gameState = GameState.Start;
    }

    
}
