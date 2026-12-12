using UnityEngine;

public class floorInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public GameObject respinToolImage;

    public void ClickTable()
    {
        if (!progression.remoteFixed)
        {
            hintMessage.ShowMessage(
                "Nothing useful here."
            );
            return;
        }

        if (!progression.respinToolFound)
        {
            progression.respinToolFound = true;

            respinToolImage.SetActive(true);

            hintMessage.ShowMessage(
                "You found the respin tool."
            );

            return;
        }

        hintMessage.ShowMessage(
            "Nothing else useful here."
        );
    }
}
