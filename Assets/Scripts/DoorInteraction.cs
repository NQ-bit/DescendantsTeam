using TMPro;
using UnityEngine;

public class DoorInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public void ClickDoor()
    {
        if (!progression.spareKeysObtained)
        {
            hintMessage.ShowMessage(
                "Please find all items before leaving for the party."
            );
            return;
        }

        Debug.Log("Door unlocked");
    }
}
