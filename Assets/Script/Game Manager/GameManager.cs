using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    
    public enum GameState { None,  Start, Playing, Victory, Defeat};

    [Header("Game State")]
    public GameState gameState;

    [Header("State Change Events")]
    public UnityEvent onStart;
    public UnityEvent onPlaying;
    public UnityEvent onVicotry;
    public UnityEvent onDefeat;

    [Header("Objectives and Objective Events")]
    [SerializeField] private GameObjective[] objectives;
    public UnityEvent OnExtractionWithCompletedObjectives;
    public UnityEvent OnExtractionwithIncompletteObjectives;


    private void Awake()
    {
        ChangeGameState(GameState.Start);
    }

    public void ChangeGameState(GameState state)
    {
        if (state == gameState)
            return;

        gameState = state;

        switch (gameState)
        {
            case GameState.Start:
                onStart?.Invoke();
                break;
            case GameState.Playing:
                onPlaying?.Invoke(); 
                break;
            case GameState.Victory: 
                onVicotry?.Invoke(); 
                break;
            case GameState.Defeat:
                onDefeat?.Invoke();
                break;
        }
    }

    public void ObjectiveChecker()
    {
        if (objectives != null)
        {
            int objectivesCompleted = 0;

            foreach (GameObjective o in objectives)
            {
                if (o.IsObjectiveCompleted())
                {
                    objectivesCompleted++;
                }
            }

            if (objectivesCompleted == objectives.Length)
            {
                OnExtractionWithCompletedObjectives?.Invoke();
                StartCoroutine("ExtractionCountdown");
            }

            else
            {
                OnExtractionwithIncompletteObjectives?.Invoke();
            }
        }
    }

    private IEnumerator ExtractionCountdown()
    {
        yield return new WaitForSeconds(5);
        ChangeGameState(GameState.Victory);
    }

    public void HasLost()
    {
        ChangeGameState(GameState.Defeat);
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }
}
