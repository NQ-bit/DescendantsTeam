using TMPro;
using UnityEngine;

public class HintMessage : MonoBehaviour
{
    public TMP_Text hintText;

    // Optional image that may be shown with some messages
    public GameObject respinToolImage;

    public void ShowMessage(string message)
    {
        hintText.text = message;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (!gameObject.activeSelf)
            return;

        if (Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space))
        {
            gameObject.SetActive(false);

            if (respinToolImage != null)
            {
                respinToolImage.SetActive(false);
            }
        }
    }
}
