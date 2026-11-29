using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class cutScene2 : MonoBehaviour
{
    /// <summary>
    /// This script is only for the cutscene. It should be use for only for transitioning the cutscene to the bedroom scene. 
    /// </summary>
   
    public TMP_Text dialogueText;
    public string[] dialogues;
    public string nextSceneName;

    private int currentIndex = 0;
    public float typingSpeed = 0.05f;

    private Coroutine typingCoroutine;

    void Start()
    {
        typingCoroutine = StartCoroutine(TypeDialogue());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (dialogueText.text == dialogues[currentIndex])
            {
                NextDialogue();
            }
            else
            {
                if (typingCoroutine != null)
                {
                    StopCoroutine(typingCoroutine);
                }

                dialogueText.text = dialogues[currentIndex];
            }
        }
    }

    IEnumerator TypeDialogue()
    {
        dialogueText.text = "";

        foreach (char letter in dialogues[currentIndex])
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    void NextDialogue()
    {
        currentIndex++;

        if (currentIndex < dialogues.Length)
        {
            typingCoroutine = StartCoroutine(TypeDialogue());
        }
        else
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
