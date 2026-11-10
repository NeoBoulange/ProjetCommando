using UnityEngine;
using UnityEngine.AI;

public class GuardAlertState : GuardBaseState, IState
{
    public GuardAlertState(GuardController guard) : base(guard) { }

    private NavMeshAgent navMesh;
    private Transform target;
    public bool hasForgotten;

    private bool isFirstTimeEntering = true;

    public override void Enter()
    {
        if (isFirstTimeEntering)
        {
            navMesh = Guard.GetComponent<NavMeshAgent>();
            target = Guard.Target;
            isFirstTimeEntering = false;
        }


        hasForgotten = false;
        Guard.StartCoroutine("GuardMemory");
        navMesh.isStopped = false;
        

        if (Guard.detection.IsDetected())
        {
            navMesh.destination = target.position;
            Guard.SetLastKnownPosition(target.position);
        }

        else
        {
            navMesh.destination = Guard.GetLastKnownPosition;
        }

    }

    public override void Tick()
    {
        if (Guard.detection.IsDetected())
        {
            Guard.StopCoroutine("GuardMemory");
            Guard.StartCoroutine("GuardMemory");
             
            if (!navMesh.pathPending)
            {
                navMesh.destination = target.position;
            }

            if (Guard.IsTargetInAttackRange())
                Guard.SwitchToShooting();
        }

        else
        {
            if (hasForgotten)
                Guard.SwitchToPatrol();
        }
    }

    public override void Exit()
    {
        navMesh.isStopped = true;
        navMesh.ResetPath();
    }
}
