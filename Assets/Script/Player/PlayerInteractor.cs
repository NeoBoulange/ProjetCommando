using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private InputActionAsset IAA;
    private InputAction interactAction;
    private IInteractible interactibleInRange;
    private PlayerInventory inventory;

    private void Awake()
    {
        interactAction = IAA.FindAction("Interact");
        inventory = GetComponent<PlayerInventory>();
    }

    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject.TryGetComponent<IInteractible>(out IInteractible interactible))
        {
            Debug.Log("Ping " + interactible.ToString());
            interactibleInRange = interactible;
        }
    }

    private void OnTriggerExit(Collider col)
    {
        if (col.gameObject.TryGetComponent<IInteractible>(out IInteractible interactible))
        {
            Debug.Log("Pong " + interactible.ToString());
            interactibleInRange = null;
        }
    }

    private void Update()
    {
        if (interactibleInRange != null)
            PlayerInteract();
    }

    private void PlayerInteract()
    {
        if (interactAction.IsPressed() && interactibleInRange.CanInteract())
        {
            if (interactibleInRange.key == keyNeeded.None)
            {
                interactibleInRange.Interact();
            }

            else
            {
                if (interactibleInRange.key == keyNeeded.Red && inventory.hasRedKey)
                    interactibleInRange.Interact();

                else if (interactibleInRange.key == keyNeeded.Blue && inventory.hasBlueKey)
                    interactibleInRange.Interact();

                else if (interactibleInRange.key == keyNeeded.Green && inventory.hasGreenKey)
                    interactibleInRange.Interact();

                else if (interactibleInRange.key == keyNeeded.Yellow && inventory.hasYellowKey)
                    interactibleInRange.Interact();
            }
        }
    }
}
