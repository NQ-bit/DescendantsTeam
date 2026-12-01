using UnityEngine;
using UnityEngine.UI;
public class clockGlow : MonoBehaviour
{
    public GameObject objectivePanel;

    public AudioSource audioSource;
    public AudioClip clockSound;

    private bool canClickClock = false;

    private Vector3 originalScale;
    private bool pulseActive = false;

    void Start()
    {
        originalScale = transform.localScale;

        pulseActive = true;

        if (objectivePanel != null)
            objectivePanel.SetActive(false);
    }

    void Update()
    {
        if (pulseActive)
        {
            float scale = 1f + Mathf.Sin(Time.time * 4f) * 0.1f;
            transform.localScale = originalScale * scale;
        }
    }

    public void EnableClock()
    {
        Debug.Log("CLOCK ENABLED");

        canClickClock = true;
        pulseActive = true;

        if (audioSource != null && clockSound != null)
        {
            audioSource.PlayOneShot(clockSound);
        }
    }

    public void ClickClock()
    {
        Debug.Log("CLOCK CLICKED");

        pulseActive = false;
        transform.localScale = originalScale;

        if (objectivePanel != null)
        {
            objectivePanel.SetActive(true);
        }
    }
}
