using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class PortalScript : MonoBehaviour
{
    [SerializeField] private bool reverseDirection = false;

    private Collider currentObject;
    private float enterSide;

    private BoxCollider portalCollider;

    private int blueLayer;
    private int redLayer;

    private void Awake()
    {
        portalCollider = GetComponent<BoxCollider>();

        blueLayer = LayerMask.NameToLayer("Blue");
        redLayer = LayerMask.NameToLayer("Red");
    }

    private float GetSide(Collider other)
    {
        Vector3 portalCenter = transform.TransformPoint(portalCollider.center);

        Vector3 normal;

        if (reverseDirection)
        {
            normal = -transform.forward;
        }
        else
        {
            normal = transform.forward;
        }

        return Vector3.Dot(other.bounds.center - portalCenter, normal);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentObject != null)
        {
            return;
        }

        if (other.gameObject.layer != blueLayer && other.gameObject.layer != redLayer)
        {
            return;
        }

        currentObject = other;
        enterSide = GetSide(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other != currentObject)
        {
            return;
        }

        float exitSide = GetSide(other);

        if (enterSide > 0 && exitSide < 0)
        {
            if (other.gameObject.layer == blueLayer)
            {
                other.gameObject.layer = redLayer;
            }
            else if (other.gameObject.layer == redLayer)
            {
                other.gameObject.layer = blueLayer;
            }
        }

        currentObject = null;
    }

    private void OnDisable()
    {
        currentObject = null;
    }
}