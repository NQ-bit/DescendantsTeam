using UnityEngine;
using TMPro;

public class tvInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public VHSPuzzleOpener puzzleOpener;

    public GameObject batteries;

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

            batteries.SetActive(false);

            hintMessage.ShowMessage(
                "You inserted the batteries into the remote. The TV can now be used."
            );

            return;
        }

        // NEW SECTION
        if (!progression.respinToolFound)
        {
            hintMessage.ShowMessage(
                "Please find the respin tool to fix the VHS tapes."
            );

            return;
        }

        // VHS puzzle only opens after respin tool found
        puzzleOpener.OpenPuzzle();
    }
}
