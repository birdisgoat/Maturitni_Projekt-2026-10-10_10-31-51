
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPickUpScript : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform holdPoint;
    [SerializeField] private float pickupDistance = 3f;
    [SerializeField] private float throwForce = 3f;
    [SerializeField] private float upwardForce = 1f;

    public Canvas pickUpUi;
    private PickUpObjectScript heldObject;

    private void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldObject == null)
            {
                Pickup();
            }
            else
            {
                Drop();
            }
        }

        CheckPickup();
    }
    private void CheckPickup()
    {
        if (heldObject != null)
        {
            pickUpUi.gameObject.SetActive(false);
            return;
        }

        Ray ray = new Ray(playerCamera.transform.position,playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance, playerCamera.cullingMask, QueryTriggerInteraction.Ignore))
        {
            PickUpObjectScript obj = hit.collider.GetComponentInParent<PickUpObjectScript>();

            if (obj != null)
            {
                pickUpUi.gameObject.SetActive(true);
                return;
            }
        }

        pickUpUi.gameObject.SetActive(false);
    }
    private void Pickup()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, pickupDistance, playerCamera.cullingMask, QueryTriggerInteraction.Ignore))
        {
            PickUpObjectScript obj = hit.collider.GetComponentInParent<PickUpObjectScript>();

            if (obj == null)
            {
                return;
            }

            heldObject = obj;

            heldObject.rb.linearVelocity = Vector3.zero;
            heldObject.rb.angularVelocity = Vector3.zero;

            heldObject.rb.isKinematic = true;
            heldObject.rb.useGravity = false;

            heldObject.transform.SetParent(holdPoint);
            heldObject.transform.localPosition = Vector3.zero;
            heldObject.transform.localRotation = Quaternion.identity;
        }
    }

    private void Drop()
    {
        heldObject.transform.SetParent(null);

        heldObject.rb.isKinematic = false;
        heldObject.rb.useGravity = true;

        Vector3 throwDirection = playerCamera.transform.forward * throwForce + Vector3.up * upwardForce;

        heldObject.rb.AddForce(throwDirection, ForceMode.Impulse);

        heldObject = null;
    }
}
