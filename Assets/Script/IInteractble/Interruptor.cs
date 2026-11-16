using System;
using System.Collections;
using UnityEngine;

public class Interruptor : MonoBehaviour, IInteractible
{
    private bool canInteract;
    private MeshRenderer meshR;
    [SerializeField] private Material activatedMaterial;
    [SerializeField] private Material deactivatedMaterial;
    [SerializeField] private float interactionCooldown;
    [SerializeField] private GameObject[] objects;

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
    }

    public bool CanInteract()
    {
        return canInteract;
    }

    public void Interact()
    {
        canInteract = false;

        foreach (GameObject obj in objects)
        {
            obj.SetActive(!obj.activeSelf);
        }

        if (!objects[0].activeSelf)
            meshR.material = activatedMaterial;

        else 
            meshR.material = deactivatedMaterial;

        StartCoroutine("Cooldown");
    }

    private IEnumerator Cooldown()
    {
        yield return new WaitForSeconds(interactionCooldown);
        canInteract = true;
    }
}
