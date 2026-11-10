using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolling : MonoBehaviour
{
    private NavMeshAgent navMesh;
    [SerializeField] private KeyPointNode startKeyPoint;
    private KeyPointNode currentKeyPoint;
    private KeyPointNode previousKeyPoint;
    [SerializeField] private float pauseDuration;
    [SerializeField] private float stoppingDelta;

    void Awake()
    {
        navMesh = GetComponent<NavMeshAgent>();
        currentKeyPoint = startKeyPoint;
        previousKeyPoint = currentKeyPoint;
    }

    void Start()
    {
        Patrol();
    }

    void FixedUpdate()
    {
        if (!navMesh.pathPending)
        {
            if (navMesh.pathStatus == NavMeshPathStatus.PathComplete)
            {
                if (navMesh.remainingDistance < navMesh.stoppingDistance + stoppingDelta && !navMesh.isStopped)
                {
                    navMesh.isStopped = true;
                    StartCoroutine("PatrolPause");
                }
            }

            else
                ChangeKeyPoint();
        }
    }

    private void Patrol()
    {
        if (navMesh.isOnNavMesh)
        {
            navMesh.destination =currentKeyPoint.pos;
        }
    }

    private IEnumerator PatrolPause()
    {
        yield return new WaitForSeconds(pauseDuration);
        ChangeKeyPoint();
        yield break;
    }

    private void ChangeKeyPoint()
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
