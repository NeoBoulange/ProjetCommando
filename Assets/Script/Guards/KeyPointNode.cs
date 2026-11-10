using UnityEngine;

public class KeyPointNode : MonoBehaviour
{
    public KeyPointNode[] neighbours;
    [HideInInspector] public Vector3 pos;

    void Awake()
    {
        pos = transform.position;
    }
}
