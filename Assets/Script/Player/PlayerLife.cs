using JetBrains.Annotations;
using UnityEngine;

public class PlayerLife : MonoBehaviour
{
    [SerializeField] private int lives;
    [SerializeField] private GameManager gameManager;

    public void LostALife()
    {
        lives--;

        if (lives == 0)
        {
            gameManager.ChangeGameState(GameManager.GameState.Defeat);
        }
    }
}
