using UnityEngine;
using UnityEngine.Events;

public class Extraction : MonoBehaviour
{
    public UnityEvent hasReachedExtractionZone;
    public UnityEvent hasLeftExtractionZone;

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            hasReachedExtractionZone?.Invoke();
        }
    }

    private void OnTriggerExit(Collider col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            hasLeftExtractionZone?.Invoke();
        }
    }
}
