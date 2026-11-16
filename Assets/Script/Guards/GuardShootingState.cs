using UnityEngine;
using UnityEngine.AI;

public class GuardShootingState : GuardBaseState, IState
{
    public GuardShootingState(GuardController guard) : base(guard) { }

    private Transform target;
    public bool isReloading;

    private bool isFirstTimeEntering = true;

    public override void Enter()
    {

        if (isFirstTimeEntering)
        {
            target = Guard.Target;

            isFirstTimeEntering = false;
        }

        Guard.StartCoroutine("Reload");
    }

    public override void Tick()
    {
        Guard.FaceTarget();

        if (Guard.IsTargetInAttackRange())
        {
            if (!isReloading)
            {
                Debug.Log("Shoot");
                Guard.StartCoroutine("Reload");
            }

            Guard.SetLastKnownPosition(target.position);
        }

        else
        {
            Guard.SwitchToAlert();
        }
    }

    public override void Exit()
    {
        Guard.StopCoroutine("Reload");
    }
}
