using UnityEngine;
using UnityEngine.AI;

public class GuardPatrolState : GuardBaseState, IState
{
    public GuardPatrolState(GuardController guard) : base(guard) { }

    private NavMeshAgent navMesh;
    private KeyPointNode currentKeyPoint;
    private KeyPointNode previousKeyPoint;

    private bool isFirstTimeEntering = true;

    public override void Enter()
    {
        if (isFirstTimeEntering)
        {
            navMesh = Guard.GetComponent<NavMeshAgent>();
            currentKeyPoint = Guard.startKeyPoint;
            previousKeyPoint = currentKeyPoint;

            isFirstTimeEntering = false;
        }

        navMesh.isStopped = false;
        Patrol();
    }

    public override void Tick()
    {
        if (Guard.detection.IsDetected())
            Guard.SwitchToAlert();

        if (!navMesh.pathPending)
        {
            if (navMesh.pathStatus == NavMeshPathStatus.PathComplete)
            {
                if (navMesh.remainingDistance < navMesh.stoppingDistance && !navMesh.isStopped)
                {
                    
                    navMesh.isStopped = true;
                    Guard.StartCoroutine("PatrolPause");
                }
            }

            else
                ChangeKeyPoint();
        }
    }

    public override void Exit()
    {
        Guard.StopCoroutine("PatrolPause");
        navMesh.isStopped = true;
        navMesh.ResetPath();
    }

    private void Patrol()
    {
        if (navMesh.isOnNavMesh)
        {
            navMesh.destination = currentKeyPoint.pos;
        }
    }

    public void ChangeKeyPoint()
    {
        if (currentKeyPoint.neighbours.Length == 1)
        {
            previousKeyPoint = currentKeyPoint;
            currentKeyPoint = currentKeyPoint.neighbours[0];
        }

        else if (currentKeyPoint.neighbours.Length == 2)
        {
            if (previousKeyPoint != currentKeyPoint.neighbours[0])
            {
                previousKeyPoint = currentKeyPoint;
                currentKeyPoint = currentKeyPoint.neighbours[0];
            }

            else
            {
                previousKeyPoint = currentKeyPoint;
                currentKeyPoint = currentKeyPoint.neighbours[1];
            }
        }

        else
        {
            bool isDifferent = false;

            while (!isDifferent)
            {
                int randomIndex = UnityEngine.Random.Range(0, currentKeyPoint.neighbours.Length);

                if (previousKeyPoint != currentKeyPoint.neighbours[randomIndex])
                {
                    previousKeyPoint = currentKeyPoint;
                    currentKeyPoint = currentKeyPoint.neighbours[randomIndex];
                    isDifferent = true;
                }
            }
        }

        navMesh.isStopped = false;
        Patrol();
    }
}
