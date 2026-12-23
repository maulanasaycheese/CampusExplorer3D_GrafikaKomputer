using UnityEngine;

public class InteractableInfo : MonoBehaviour
{
    [TextArea] public string information = "Objek kampus.";
    public string objectTitle = "Informasi";

    public void ShowInfo()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ShowMessage(objectTitle + ": " + information);
    }
}
