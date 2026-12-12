using UnityEngine;

public class DrawerItem : MonoBehaviour
{
    public string itemName;
    public clueProgression progression;

    public void ClickItem()
    {
        ItemPopupController.Instance.ShowPopup(itemName);

        if (itemName == "Old Remote")
        {
            progression.remoteFound = true;

            Debug.Log("Remote Found");
        }
    }
}
