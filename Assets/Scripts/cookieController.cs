using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class cookieController : MonoBehaviour
{
    public Image jarImage;
    public AudioSource audioSource;     
    public AudioClip exitSound;

    public TMP_Text lockedMessageText;
    public clueProgression progression;

    public void Show(Sprite sprite)
    {
        jarImage.sprite = sprite;
        gameObject.SetActive(true);

        if (!progression.safeCodeFound)
        {
            lockedMessageText.gameObject.SetActive(true);

            lockedMessageText.text =
                "Please find the code in order to open.";
        }
        else
        {
            lockedMessageText.gameObject.SetActive(false);
            progression.secretItemFound = true;
        }
    }

    public void Close()
    {
        audioSource.PlayOneShot(exitSound);
        gameObject.SetActive(false);
    }
}
