using UnityEngine;

public class BackgroundParallax : MonoBehaviour
{
    public float parallaxAmount = 10f; // How much the image should move
    private Vector3 startPos;

    void Start()
    {
        //save initial position
        startPos = transform.localPosition;
    }

    void Update()
    {
        // Get current mouse position in pixels
        Vector2 mousePos = Input.mousePosition;
        float x = (mousePos.x / Screen.width - 0.5f) * 2f;
        float y = (mousePos.y / Screen.height - 0.5f) * 2f;

        Vector3 offset = new Vector3(x, y, 0f) * parallaxAmount;
        transform.localPosition = startPos + offset;
    }
}
