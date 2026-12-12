using UnityEngine;
using TMPro;

public class tvInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public void ClickTV()
    {
        if (!progression.remoteFound)
        {
            hintMessage.ShowMessage(
                "To watch a show, please find the remote."
            );
            return;
        }

        if (!progression.batteriesFound)
        {
            hintMessage.ShowMessage(
                "Please find the batteries to fix the remote."
            );
            return;
        }

        if (!progression.remoteFixed)
        {
            progression.remoteFixed = true;
            progression.tvUnlocked = true;

            hintMessage.ShowMessage(
                "The TV can now be used."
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

        Debug.Log("OPEN VHS PUZZLE");
    }
}
