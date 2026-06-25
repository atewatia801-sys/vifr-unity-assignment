using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private float interactDistance = 10f;

    private IInteractable lastInteracted;

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            if (interactable != null && interactable != lastInteracted)
            {
                lastInteracted = interactable;
                interactable.Interact();
            }
        }
        else
        {
            lastInteracted = null;
        }
    }
}