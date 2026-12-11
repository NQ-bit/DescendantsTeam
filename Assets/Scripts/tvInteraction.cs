using UnityEngine;
using TMPro;

public class tvInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public void ClickTV()
    {
        if (!progression.remoteFixed)
        {
            hintMessage.ShowMessage(
                "To watch a show, please find the remote."
            );
            return;
        }

        if (!progression.respinToolFound)
        {
            hintMessage.ShowMessage(
                "Please find the respin tool to fix the VHS tapes."
            );
            return;
        }

        Debug.Log("TV Unlocked");
    }
}
