using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MonsterReveal : MonoBehaviour
{
    public GameObject monsterPanel;
    public GameObject monsterImage1;
    public GameObject monsterImage2;
    public GameObject monsterImage3;

    public TMP_Text monsterDialogueText;

    public string nextSceneName = "LivingRoom";

    //Sounds for Monster Exit from Bedroom
    public AudioSource audioSource;

    public AudioClip monsterSound1;
    public AudioClip monsterSound2;
    public AudioClip monsterSound3;

    public void StartReveal()
    {
        Debug.Log("Monster Reveal Started");
        StartCoroutine(ShowReveal());
    }

    IEnumerator ShowReveal()
    {
        Debug.Log(monsterImage1);
        Debug.Log(monsterImage2);
        Debug.Log(monsterImage3);
        Debug.Log(monsterDialogueText);

        Debug.Log("ShowReveal Running");
        monsterPanel.SetActive(true);

        monsterImage1.SetActive(true);
        monsterDialogueText.text = "You're really going to leave?";
        audioSource.PlayOneShot(monsterSound1);
        monsterImage2.SetActive(false);
        monsterImage3.SetActive(false);

        yield return new WaitForSeconds(3f);

        monsterImage1.SetActive(false);
        monsterImage2.SetActive(true);

        audioSource.PlayOneShot(monsterSound2);
        monsterDialogueText.text = "You know how this always ends.";
        yield return new WaitForSeconds(3f);

        monsterImage2.SetActive(false);
        monsterImage3.SetActive(true);

        audioSource.PlayOneShot(monsterSound2);
        monsterDialogueText.text = "Stay where it's safe.";
        yield return new WaitForSeconds(4f);

        SceneManager.LoadScene(nextSceneName);
    }
}
