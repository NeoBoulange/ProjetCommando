using UnityEngine;

public class GameObjective : MonoBehaviour
{
    private bool isObjectiveCompleted;

    private void Awake()
    {
        isObjectiveCompleted = false;
    }

    public void Complete()
    {
        isObjectiveCompleted = true;
    }

    public bool IsObjectiveCompleted()
    {
        return isObjectiveCompleted;
    }
}
