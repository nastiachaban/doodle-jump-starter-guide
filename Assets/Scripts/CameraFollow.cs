using UnityEngine;

[ExecuteAlways]
public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public SpriteRenderer background;

    Camera viewCamera;

    void OnEnable()
    {
        viewCamera = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        // Camera width = orthographic size * 2 * aspect ratio.
        if (background != null)
        {
            viewCamera.orthographicSize = background.bounds.size.x / (2f * viewCamera.aspect);
        }

        // Follow new heights, but stay up when the player falls.
        if (Application.isPlaying && player != null && player.position.y > transform.position.y)
        {
            transform.position = new Vector3(transform.position.x, player.position.y, transform.position.z);
        }
    }
}
