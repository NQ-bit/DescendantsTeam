using UnityEngine;
using System.Collections;

public class DrawerSystemManager : MonoBehaviour
{
    public GameObject drawerPanel;
    public GameObject itemPopupPanel;

    public AudioClip foundItemSound;
    public AudioClip declineItemSound;
    public TMPro.TMP_Text PopupText;

    public GameObject yesButton;
    public GameObject noButton;

    public AudioClip drawerOpenSound;
    public AudioClip drawerCloseSound;

    private AudioSource audioSource;

    public clueProgression progression;

    public GameObject clock;
    public GameObject pillowLeft;
    public GameObject pillowRight;

    public GameObject couchSystem; 

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        drawerPanel.SetActive(false);
        itemPopupPanel.SetActive(false);
    }

    public void OpenDrawer()
    {
        audioSource.PlayOneShot(drawerOpenSound, 3.0f);

        drawerPanel.SetActive(true);

        couchSystem.SetActive(false);
        clock.SetActive(false);
    }

    public void ShowItemPopup()
    {
        itemPopupPanel.SetActive(true);
    }

    public void KeepItem()
    {
        progression.remoteFound = true;

        Debug.Log("REMOTE FOUND");

        audioSource.PlayOneShot(foundItemSound);

        PopupText.text =
            "Good job, you have found the remote, but now you need to find the batteries.";

        noButton.SetActive(false);

        StartCoroutine(WaitBeforeClosing(5f));
    }

    public void DeclineItem()
    {
        audioSource.PlayOneShot(declineItemSound);
        StartCoroutine(CloseAfterSound(declineItemSound.length));
        //CloseAll();
    }

    private IEnumerator CloseAfterSound(float delay)
    {
        yield return new WaitForSeconds(delay);

        audioSource.PlayOneShot(drawerCloseSound);

        itemPopupPanel.SetActive(false);
        drawerPanel.SetActive(false);

        clock.SetActive(true);
        pillowLeft.SetActive(true);
        pillowRight.SetActive(true);

        noButton.SetActive(true);
    }

    private IEnumerator WaitBeforeClosing(float delay)
    {
        yield return new WaitForSeconds(delay);

        audioSource.PlayOneShot(drawerCloseSound);

        // After waiting, close everything
        itemPopupPanel.SetActive(false);
        drawerPanel.SetActive(false);

        clock.SetActive(true);
        pillowLeft.SetActive(true);
        pillowRight.SetActive(true);

        // Re-enable NO button for next time
        noButton.SetActive(true);
    }

    public void CloseDrawer()
    {
        audioSource.PlayOneShot(drawerCloseSound);

        drawerPanel.SetActive(false);

        couchSystem.SetActive(true);
        clock.SetActive(true);

        noButton.SetActive(true);
    }

    /* private void CloseAll()
     {
         audioSource.PlayOneShot(drawerCloseSound);
         itemPopupPanel.SetActive(false);
         drawerPanel.SetActive(false);
     } */


    /* private void CloseAll()
     {
         itemPopupPanel.SetActive(false);
         drawerPanel.SetActive(false);
     } */
}
