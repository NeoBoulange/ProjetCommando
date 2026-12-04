using UnityEngine;

public class EnemyDetection : MonoBehaviour
{
    [SerializeField] private GameObject target;

    [Tooltip("Angle total du cône de vision en degrés (ex: 90° = 45° de chaque côté).")]
    [Range(10f, 180f)] [SerializeField] private float totalFOV = 90f;

    [Tooltip("Distance maximale à laquelle le garde peut voir.")]
    [SerializeField] private float range = 8f;

    private float cosHalfFOV;
    private float toTarget;

    [SerializeField] private LayerMask mask;

    [SerializeField] private bool displayGizmos;

    private void Awake()
    {
        cosHalfFOV = Mathf.Cos(totalFOV * 0.5f * Mathf.Deg2Rad);
    }

    private void FixedUpdate()
    {
        //Debug.Log(IsDetected(gameObject, totalFOV, range));
    }

    public bool IsDetected()
    {

        if (target == null)
            return false;

        Vector3 distancetoTarget = target.transform.position - transform.position;
        distancetoTarget.y = 0;
        bool withinDistance = distancetoTarget.sqrMagnitude <= range * range;

        if (withinDistance)
        {
            distancetoTarget.Normalize();
            Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z);
            flatForward.Normalize();

            toTarget = Vector3.Dot(distancetoTarget, flatForward);

            bool insideAngle = toTarget >= cosHalfFOV;

            if (insideAngle)
            {
                RaycastHit hit;

                if (Physics.Raycast(transform.position, distancetoTarget, out hit, range,  mask, QueryTriggerInteraction.Ignore))
                {

                    if (hit.collider.gameObject.layer == 3)
                        return false;

                    else if (hit.collider.gameObject.layer == 6)
                    {
                        if (hit.transform == target.transform || hit.transform.IsChildOf(target.transform))
                        {
                            return true;
                        }

                        else
                            return false;
                    }

                    else
                        return false;
                }

                else
                    return false;
            }

            else
                return false;
        }

        else
            return false;
    }

    private void OnDrawGizmos()
    {
        if (displayGizmos)
        {
            if (IsDetected())
                Gizmos.color = Color.red;
            else
                Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(transform.position, range);

            Quaternion rotation = Quaternion.Euler(0, totalFOV / 2, 0);
            Quaternion inverseRotation = Quaternion.Inverse(rotation);


            Vector3 rotatedDirection = rotation * transform.forward;
            Vector3 inverseRotatedDirection = inverseRotation * transform.forward;

            Vector3 targetPosition = transform.position + (rotatedDirection * range);
            Vector3 inverseTargetPosition = transform.position + (inverseRotatedDirection * range);

            Gizmos.DrawLine(transform.position, targetPosition);
            Gizmos.DrawLine(transform.position, inverseTargetPosition);

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, target.transform.position);
        }
    }

}
