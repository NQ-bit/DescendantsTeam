using UnityEngine;

public class floorInteraction : MonoBehaviour
{
    public HintMessage hintMessage;
    public clueProgression progression;

    public void ClickFloor()
    {
        if (!progression.respinToolFound)
        {
            hintMessage.ShowMessage(
                "Mystery item locked. Please check the TV."
            );
            return;
        }

        Debug.Log("Floor Puzzle Open");
    }
}
