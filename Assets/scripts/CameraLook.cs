using UnityEngine;

public class CameraLook : MonoBehaviour
{
    public float mouseSensitivity = 100f;
    public bool keepPlayerUpright = true;

    private float xRotation = 0f;
    private Transform playerRoot;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        playerRoot = transform.parent;

        xRotation = transform.localEulerAngles.x;
        if (xRotation > 180f)
            xRotation -= 360f;

        if (keepPlayerUpright)
            RemovePlayerTilt();
    }

    void LateUpdate()
    {
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Vertical rotation only — horizontal is handled by FirstPersonController on the player body
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (keepPlayerUpright)
            RemovePlayerTilt();
    }

    private void RemovePlayerTilt()
    {
        if (playerRoot == null)
            return;

        Vector3 rootEuler = playerRoot.eulerAngles;
        playerRoot.rotation = Quaternion.Euler(0f, rootEuler.y, 0f);
    }
}
