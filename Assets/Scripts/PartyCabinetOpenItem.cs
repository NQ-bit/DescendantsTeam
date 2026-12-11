using UnityEngine;



public class PartyCabinetOpenItem : MonoBehaviour
{
    public GameObject partyItemPanel;
    public CabinetInkController inkController;
    public DialogueManager mainDialogueManager;

    public HintMessage hintMessage;
    public clueProgression progression;

    public void OpenCabinet()
    {
        if (!progression.spareKeysObtained)
        {
            hintMessage.ShowMessage(
                "Please find your car keys."
            );

            return;
        }

        partyItemPanel.SetActive(true);

        mainDialogueManager.enabled = false;

        inkController.StartCabinetDialogue();
    }

    public void CloseCabinet()
    {
        partyItemPanel.SetActive(false);
        mainDialogueManager.enabled = true;
    }
}
