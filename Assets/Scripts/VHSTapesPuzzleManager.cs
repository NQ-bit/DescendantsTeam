using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VHSTapesPuzzleManager : MonoBehaviour
{
    [Header("TV Screen")]
    public Image tvScreen;

    [Header("Narrative")]
    public TMP_Text narrativeText;

    [Header("Screen Images")]
    public Sprite wrongImage1;
    public Sprite wrongImage2;
    public Sprite wrongImage3;
    public Sprite codeImage;

    [Header("Progression")]
    public clueProgression progression;

    [Header("Code")]
    public string cookieJarCode = "William@Here";

    public void ClickTape1()
    {
        narrativeText.text =
            "Maybe it's this one?";

        tvScreen.sprite = wrongImage1;
    }

    public void ClickTape2()
    {
        narrativeText.text =
            "For sure it's this one?";

        tvScreen.sprite = wrongImage2;
    }

    public void ClickTape3()
    {
        narrativeText.text =
            "Ok, why did I even create this contraption again?";

        tvScreen.sprite = wrongImage3;
    }

    public void ClickTape4()
    {
        narrativeText.text =
            "Finally!";

        tvScreen.sprite = codeImage;

        progression.tvPuzzleCompleted = true;
        progression.safeCodeFound = true;
        progression.spareKeysObtained = true;
      //  progression.cookieJarCodeFound = true;

        Debug.Log("COOKIE JAR CODE FOUND");

        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.AddCode(cookieJarCode);
        }
    }

    public void ClosePuzzle()
    {
        gameObject.SetActive(false);
    }
}
