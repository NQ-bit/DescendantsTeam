using UnityEngine;

public class clockObjectivePanel : MonoBehaviour
{
    public clockGlow clockScript;

    void Update()
    {
        if (gameObject.activeSelf &&
           (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space)))
        {
            gameObject.SetActive(false);

            if (clockScript != null)
            {
                clockScript.enabled = false;
            }
        }
    }
}
