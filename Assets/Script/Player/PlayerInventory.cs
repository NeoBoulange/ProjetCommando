using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public bool hasRedKey;
    public bool hasGreenKey;
    public bool hasBlueKey;
    public bool hasYellowKey;

    public void GiveKey(keyNeeded key)
    {
        switch (key)
        {
            case (keyNeeded.None):
                return;

            case (keyNeeded.Blue):
                hasBlueKey = true;
                break;

            case (keyNeeded.Red):
                hasRedKey = true;
                break;

            case (keyNeeded.Green):
                hasGreenKey = true;
                break;

            case (keyNeeded.Yellow):
                hasYellowKey = true;
                break;
        }
    }
}
