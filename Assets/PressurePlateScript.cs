using UnityEngine;

public class PressurePlateScript : MonoBehaviour
{
    [SerializeField] private GameObject plate;
    [SerializeField] private float pressDistance = 0.1f;
    [SerializeField] private float speed = 0.5f;

    private bool isPressed;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = plate.transform.localPosition;
    }

    void FixedUpdate()
    {
        isPressed = false;
    }

    void OnTriggerStay(Collider other)
    {
        isPressed = true;
    }

    void Update()
    {
        Vector3 targetPosition = originalPosition;

        if (isPressed)
        {
            targetPosition.y -= pressDistance;
        }

        plate.transform.localPosition = Vector3.MoveTowards(
            plate.transform.localPosition,
            targetPosition,
            speed * Time.deltaTime
        );
    }
}