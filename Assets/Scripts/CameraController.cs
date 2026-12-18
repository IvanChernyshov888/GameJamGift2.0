using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    public float panspeed = 1.5f;
    public float zoomspeed = 20f;
    public float minzoom = 3f;
    public float maxzoom = 14f;

    public float leftEdge = -40f;
    public float rightEdge = 40f;
    public float upEdge = 40f;
    public float downEdge = -40f;

    Camera cam;
    Vector3 lastmouse;
    bool dragging;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake() 
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 6f;
    }
    

    // Update is called once per frame
    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        cam.orthographicSize = Mathf.Clamp(cam.orthographicSize - scroll * zoomspeed, minzoom, maxzoom);
        //Vector3 move = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f);
        //transform.position += move.normalized * panspeed * cam.orthographicSize * Time.deltaTime;

        if (Input.GetMouseButtonDown(1)) {dragging = true; lastmouse = Input.mousePosition;}
        if (Input.GetMouseButtonUp(1)) dragging = false;

        if (dragging)
        {
            Vector3 d = Input.mousePosition - lastmouse;
            lastmouse = Input.mousePosition;
            float unitPerPixel = cam.orthographicSize * 2f / Screen.height;
            Vector3 pos = transform.position - new Vector3(d.x, d.y, 0f) * unitPerPixel;

            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            float minX = leftEdge + halfWidth;
            float maxX = rightEdge - halfWidth;
            float minY = downEdge + halfHeight;
            float maxY = upEdge - halfHeight;

            pos.x = (minX > maxX)
                ? (leftEdge + rightEdge) * 0.5f
                : Mathf.Clamp(pos.x, minX, maxX);

            pos.y = (minY > maxY)
                ? (downEdge + upEdge) * 0.5f
                : Mathf.Clamp(pos.y, minY, maxY);

            transform.position = pos;
        }
    }
}
