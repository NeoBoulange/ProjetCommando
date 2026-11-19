using UnityEngine;
using UnityEngine.Events;

public class Terminal : MonoBehaviour, IInteractible
{
    private bool canInteract;
    [SerializeField] private keyNeeded _key;
    public UnityEvent onTerminalInteract;
    [SerializeField] private Material interactedMaterial;

    public keyNeeded key
    {
        get
        {
            return _key;
        }
    }

    private void Awake()
    {
        canInteract = true;
    }

    public bool CanInteract()
    {
        return canInteract;
    }

    public void Interact()
    {
        canInteract = false;
        onTerminalInteract?.Invoke();
        this.GetComponent<Renderer>().material = interactedMaterial;
    }
}
