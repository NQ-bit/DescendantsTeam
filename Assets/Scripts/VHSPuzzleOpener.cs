using UnityEngine;

public class VHSPuzzleOpener : MonoBehaviour
{
    [SerializeField] private GameObject tvPuzzlePanel;

    public void OpenPuzzle()
    {
        Debug.Log("OpenPuzzle was called!");

        tvPuzzlePanel.SetActive(true);
    }
}
