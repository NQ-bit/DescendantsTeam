using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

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

        
        if (progression.spareKeysObtained && progression.secretItemFound)
        {
            hintMessage.ShowMessage(
                "You're ready to go."
            );
            Debug.Log("Door unlocked");
            
            return;
        }
    }
    public void LoadScene(string sceneName)
        {
            SceneManager.LoadScene(sceneName);
        }
}
