using TMPro;
using UnityEngine;

public class HintMessage : MonoBehaviour
{
    public TMP_Text hintText;

    public void ShowMessage(string message)
    {
        hintText.text = message;
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (gameObject.activeSelf &&
           (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            gameObject.SetActive(false);
        }
    }
}
