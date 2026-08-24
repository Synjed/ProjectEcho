using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public Camera playerCamera;
    public Transform holdPoint;

    public float interactionDistance = 3f;

    private ThrowableItem heldItem;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickup();
        }

        if (Input.GetMouseButtonDown(0))
        {
            ThrowHeldItem();
        }
    }

    void TryPickup()
    {
        if (heldItem != null)
            return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactionDistance))
        {
            ThrowableItem item = hit.collider.GetComponentInParent<ThrowableItem>();

            if (item != null)
            {
                heldItem = item;

                heldItem.PickUp(holdPoint);
            }
        }
    }

    void ThrowHeldItem()
    {
        if (heldItem == null)
            return;

        ThrowableItem item = heldItem;

        heldItem = null;

        item.Throw(playerCamera.transform.forward);
    }
}
