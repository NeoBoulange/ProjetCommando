using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Interruptor : MonoBehaviour, IInteractible
{
    private bool isActivated;
    private bool canInteract;
    private MeshRenderer meshR;
    [SerializeField] private Material activatedMaterial;
    [SerializeField] private Material deactivatedMaterial;
    [SerializeField] private float interactionCooldown;
    public UnityEvent OnActivation;
    public UnityEvent OnDeactivation;

    public keyNeeded key
    {
        get
        {
            return _key;
        }
    }

    [SerializeField] private keyNeeded _key;

    private void Awake()
    {
        meshR = GetComponent<MeshRenderer>();
        canInteract = true;
        isActivated = false;
    }

    public bool CanInteract()
    {
        return canInteract;
    }

    public void Interact()
    {
        canInteract = false;

        isActivated = !isActivated;

        if (!isActivated)
        {
            meshR.material = deactivatedMaterial;
            OnDeactivation?.Invoke();
        }

        else
        {
            meshR.material = activatedMaterial;
            OnActivation?.Invoke();
        }

        StartCoroutine("Cooldown");
    }

    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(interactionCooldown);
        canInteract = true;
    }
}
