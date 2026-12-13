using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;

    public float minX = -20f;
    public float maxX = 20f;
    public float minY = -26f;
    public float maxY = 4f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float x = Mathf.Clamp(
            target.position.x,
            minX + halfWidth,
            maxX - halfWidth
        );

        float y = Mathf.Clamp(
            target.position.y,
            minY + halfHeight,
            maxY - halfHeight
        );

        transform.position = new Vector3(
            x, y, transform.position.z
        );
    }
}
