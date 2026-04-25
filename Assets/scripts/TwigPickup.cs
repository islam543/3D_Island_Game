using UnityEngine;
using System;

public class TwigPickup : MonoBehaviour
{
    private bool isHeld = false;
    private bool hasBeenCollected = false;
    private bool hasBurnedInFire = false; 
    private Rigidbody rb;
    private Collider[] colliders;
    public float throwForce = 10f;
    private Transform playerCamera;

    [Header("Visual Glow")]
    public Color glowColor = new Color(1f, 0.65f, 0.2f);
    public float glowRange = 1.8f;
    public float glowMinIntensity = 1.2f;
    public float glowMaxIntensity = 2.6f;
    public float glowPulseSpeed = 3.5f;

    private Light glowLight;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        colliders = GetComponents<Collider>();
        playerCamera = Camera.main != null ? Camera.main.transform : null;
        SetupGlow();
    }

    void Update()
    {
        if (isHeld)
        {
            if (playerCamera == null && Camera.main != null)
                playerCamera = Camera.main.transform;
            if (playerCamera == null) return;

            // Follow camera
            transform.position = playerCamera.position
                + playerCamera.forward * 1f
                + playerCamera.right * 0.3f
                - playerCamera.up * 0.2f;
            transform.rotation = playerCamera.rotation;

            // Throw with right-click
            if (Input.GetMouseButtonDown(1))
            {
                SetHeldState(false);
                rb.AddForce(playerCamera.forward * throwForce, ForceMode.Impulse);
            }
        }

        UpdateGlowPulse();
    }

    void OnMouseDown()
    {
        if (!isHeld)
        {
            SetHeldState(true);

            if (!hasBeenCollected)
            {
                FireManager.EnsureInstance().AddTwig();
                hasBeenCollected = true;
            }
        }
    }

    private void SetHeldState(bool held)
    {
        isHeld = held;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = held;
        rb.useGravity = !held;

        foreach (var col in colliders)
            col.enabled = !held;

        if (glowLight != null)
            glowLight.enabled = !held;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!hasBeenCollected)
            return;
        if (hasBurnedInFire) return;

        if (IsCampfireCollider(other))
        {
            hasBurnedInFire = true;
            FireManager.EnsureInstance().OnTwigThrownIntoCampfire();

            Destroy(gameObject);
        }
    }

    private void SetupGlow()
    {
        var glowObject = new GameObject("TwigGlow");
        glowObject.transform.SetParent(transform, false);
        glowObject.transform.localPosition = Vector3.zero;

        glowLight = glowObject.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.color = glowColor;
        glowLight.range = glowRange;
        glowLight.intensity = glowMaxIntensity;
        glowLight.shadows = LightShadows.None;
    }

    private void UpdateGlowPulse()
    {
        if (glowLight == null || !glowLight.enabled)
            return;

        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * glowPulseSpeed);
        glowLight.intensity = Mathf.Lerp(glowMinIntensity, glowMaxIntensity, pulse);
    }

    private bool IsCampfireCollider(Collider other)
    {
        Transform current = other.transform;
        while (current != null)
        {
            if (string.Equals(current.tag, "fire", StringComparison.OrdinalIgnoreCase))
                return true;

            if (current.name.IndexOf("campfire", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            current = current.parent;
        }

        return false;
    }
}
