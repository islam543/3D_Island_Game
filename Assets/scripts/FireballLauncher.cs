using UnityEngine;

public class FireballLauncher : MonoBehaviour
{
    public GameObject fireballPrefab;
    public float launchForce = 20f;

    [Tooltip("How far in front of the camera to spawn the fireball (avoids terrain clipping)")]
    public float spawnDistance = 1.5f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Camera cam = Camera.main;
            if (cam == null || fireballPrefab == null) return;

            // Always use camera position + direction — not the player body's forward
            Vector3 spawnPos = cam.transform.position + cam.transform.forward * spawnDistance;
            GameObject fb = Instantiate(fireballPrefab, spawnPos, cam.transform.rotation);

            Rigidbody rb = fb.GetComponent<Rigidbody>();
            if (rb != null)
                rb.AddForce(cam.transform.forward * launchForce, ForceMode.Impulse);

            Destroy(fb, 5f);
        }
    }
}
