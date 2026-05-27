using UnityEngine;

public class PlanetInteraction : MonoBehaviour
{
    public float rotateSpeed = 0.2f;
    public float zoomSpeed = 0.005f;
    public float moveSpeed = 0.001f;

    public float minScale = 0.2f;
    public float maxScale = 3f;

    private float lastDistance;

    private Vector3 startPosition;
    private Vector3 startScale;
    private Quaternion startRotation;

    private float lastTapTime = 0f;
    public float doubleTapDelay = 0.3f;

    void Start()
    {
        startPosition = transform.localPosition;
        startScale = transform.localScale;
        startRotation = transform.localRotation;
    }

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            // Double tap untuk reset
            if (touch.phase == TouchPhase.Ended)
            {
                if (Time.time - lastTapTime < doubleTapDelay)
                {
                    ResetPlanet();
                }

                lastTapTime = Time.time;
            }

            // Swipe untuk rotasi
            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 delta = touch.deltaPosition;

                transform.Rotate(Vector3.up, -delta.x * rotateSpeed, Space.World);
                transform.Rotate(Vector3.right, delta.y * rotateSpeed, Space.World);
            }
        }

        if (Input.touchCount == 2)
        {
            Touch t1 = Input.GetTouch(0);
            Touch t2 = Input.GetTouch(1);

            float currentDistance = Vector2.Distance(t1.position, t2.position);

            if (t1.phase == TouchPhase.Began || t2.phase == TouchPhase.Began)
            {
                lastDistance = currentDistance;
                return;
            }

            float difference = currentDistance - lastDistance;

            // Zoom
            float scaleChange = difference * zoomSpeed;
            Vector3 newScale = transform.localScale + Vector3.one * scaleChange;

            float clamped = Mathf.Clamp(newScale.x, minScale, maxScale);
            transform.localScale = new Vector3(clamped, clamped, clamped);

            // Geser pakai 2 jari
            Vector2 avgDelta = (t1.deltaPosition + t2.deltaPosition) / 2f;
            transform.localPosition += new Vector3(avgDelta.x * moveSpeed, avgDelta.y * moveSpeed, 0);

            lastDistance = currentDistance;
        }
    }

    void ResetPlanet()
    {
        transform.localPosition = startPosition;
        transform.localScale = startScale;
        transform.localRotation = startRotation;
    }
}