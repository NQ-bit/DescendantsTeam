using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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
    public string cookieJarCode = "1159";

    public TMP_Text codeText;

    private Vector3 originalPosition;

    public Image sleepOverlay;
    private int wrongAnswers = 0;

    [Header("VHS Buttons")]
    public GameObject vhs1Button;
    public GameObject vhs2Button;
    public GameObject vhs3Button;
    public GameObject vhs4Button;

    void Start()
    {
        originalPosition = transform.localPosition;

        narrativeText.text =
            "Now I just have to remember which VHS tape has the code.";

        if (codeText != null)
            codeText.gameObject.SetActive(false);

        sleepOverlay.color = new Color(0, 0, 0, 0.8f);
    }

    IEnumerator ShakeScreen()
    {
        for (float i = 0; i < 0.3f; i += Time.deltaTime)
        {
            transform.localPosition =
                originalPosition + (Vector3)Random.insideUnitCircle * 10f;

            yield return null;
        }

        transform.localPosition = originalPosition;
    }

    private void IncreaseSleepiness()
    {
        wrongAnswers++;

        Color c = tvScreen.color;

        float brightness =
            Mathf.Clamp(1f - (wrongAnswers * 0.2f), 0.3f, 1f);

        c.r = brightness;
        c.g = brightness;
        c.b = brightness;

        tvScreen.color = c;

        Debug.Log("Brightness: " + brightness);
    }

    private void HideAllVHSTapes()
    {
        vhs1Button.SetActive(false);
        vhs2Button.SetActive(false);
        vhs3Button.SetActive(false);
        vhs4Button.SetActive(false);
    }

    public void ClickTape1()
    {
        narrativeText.text =
            "Maybe it's this one?";

        tvScreen.sprite = wrongImage1;

        IncreaseSleepiness();
        StartCoroutine(ShakeScreen());
    }

    public void ClickTape2()
    {
        narrativeText.text =
            "For sure it's this one?";

        tvScreen.sprite = wrongImage2;

        IncreaseSleepiness();
        StartCoroutine(ShakeScreen());
    }

    public void ClickTape3()
    {
        narrativeText.text =
            "Ok, why did I even create this contraption again?";

        tvScreen.sprite = wrongImage3;

        IncreaseSleepiness();
        StartCoroutine(ShakeScreen());
    }

    public void ClickTape4()
    {
        narrativeText.text =
        "Finally! The code is: " + cookieJarCode + "\n\nThe cookie jar can now be opened.";

        tvScreen.sprite = codeImage;

        codeText.gameObject.SetActive(true);
        codeText.text = cookieJarCode;

        progression.tvPuzzleCompleted = true;
        progression.cookieJarCodeFound = true;

        HideAllVHSTapes();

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
