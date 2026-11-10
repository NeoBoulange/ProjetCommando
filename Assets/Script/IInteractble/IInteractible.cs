using UnityEngine;

public interface IInteractible
{
    keyNeeded key {  get; }
    bool CanInteract();
    void Interact();
}

public enum keyNeeded { None, Red, Green, Blue, Yellow };
