using UnityEngine;
using UnityEngine.Events;

public class Key : MonoBehaviour, IInteractible
{
    private bool canInteract;
    private keyNeeded _key;
    [SerializeField] keyNeeded typeOfKey;
    private PlayerInventory playerInventory;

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
        playerInventory = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();
    }

    public bool CanInteract()
    {
        return canInteract;
    }

    public void Interact()
    {
        canInteract = false;
        playerInventory.GiveKey(typeOfKey);
        gameObject.SetActive(false);
    }
}
