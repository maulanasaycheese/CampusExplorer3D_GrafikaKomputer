using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 4f;

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.E) || playerCamera == null) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            InteractableInfo info = hit.collider.GetComponentInParent<InteractableInfo>();
            if (info != null) info.ShowInfo();
            else if (GameManager.Instance != null)
                GameManager.Instance.ShowMessage("Tidak ada informasi pada objek ini.");
        }
    }
}
