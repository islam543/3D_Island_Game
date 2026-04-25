using UnityEngine;
using TMPro;
using System.Collections;

public class FireManager : MonoBehaviour
{
    public static FireManager instance;

    [Header("UI")]
    public TextMeshProUGUI twigCountText;

    [Header("Particles")]
    public ParticleSystem campfire;
    public ParticleSystem volcanoEruption;

    [Header("Eruption")]
    public GameObject fireballPrefab;
    public int fireballCount = 8;
    public float fireballForce = 12f;
    public Transform volcanoSpawnPoint;

    [Header("Glow Settings")]
    public float glowDuration = 3f;          // How long the glow lasts
    public float glowEmissionRate = 150f;
    public float normalEmissionRate = 40f;
    public float glowMinSize = 1.5f;
    public float glowMaxSize = 2.5f;
    public float normalMinSize = 0.8f;
    public float normalMaxSize = 1.5f;
    public Color glowColor = new Color(1f, 0.45f, 0f);

    [Header("Gameplay")]
    public int twigsNeededForEruption = 5;

    [Header("Audio")]
    public AudioSource volcanoAudio;

    private int twigCount = 0;
    private int twigsFedToCampfire = 0;
    private Coroutine glowCoroutine;
    private bool eruptionTriggered = false;

    private ParticleSystem.MinMaxCurve defaultEmissionRate;
    private ParticleSystem.MinMaxCurve defaultStartSize;
    private ParticleSystem.MinMaxGradient defaultStartColor;
    private bool hasCachedCampfireDefaults = false;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        AutoAssignReferences();
        CacheCampfireDefaults();
        UpdateTwigText();
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;

        AutoAssignReferences();
        CacheCampfireDefaults();
    }

    public static FireManager EnsureInstance()
    {
        if (instance != null) return instance;

        instance = FindFirstObjectByType<FireManager>();
        if (instance != null)
        {
            instance.AutoAssignReferences();
            instance.CacheCampfireDefaults();
            instance.UpdateTwigText();
            return instance;
        }

        var managerObject = new GameObject("FireManager");
        instance = managerObject.AddComponent<FireManager>();
        return instance;
    }

    public void AddTwig()
    {
        twigCount++;
        UpdateTwigText();
    }

    public void OnTwigThrownIntoCampfire()
    {
        twigsFedToCampfire++;

        // Stop any existing glow and restart it (prevents stacking)
        if (glowCoroutine != null)
            StopCoroutine(glowCoroutine);
        glowCoroutine = StartCoroutine(GlowUp());

        if (twigsFedToCampfire >= twigsNeededForEruption)
            TriggerEruption();
    }

    private void UpdateTwigText()
    {
        if (twigCountText == null)
            AutoAssignReferences();

        if (twigCountText != null)
            twigCountText.text = "Twigs: " + twigCount;
    }

    private void AutoAssignReferences()
    {
        if (twigCountText == null)
        {
            var uiRoot = GameObject.Find("TwigCountText");
            if (uiRoot != null)
                twigCountText = uiRoot.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        if (campfire == null)
        {
            var campfireRoot = GameObject.Find("Campfire");
            if (campfireRoot != null)
                campfire = campfireRoot.GetComponentInChildren<ParticleSystem>(true);
        }

        if (volcanoEruption == null)
        {
            var volcanoFxRoot = GameObject.Find("vfx_Smoke_01");
            if (volcanoFxRoot != null)
                volcanoEruption = volcanoFxRoot.GetComponent<ParticleSystem>();
        }

        if (volcanoAudio == null)
        {
            var volcanoAudioRoot = GameObject.Find("volcanoAudio");
            if (volcanoAudioRoot != null)
                volcanoAudio = volcanoAudioRoot.GetComponent<AudioSource>();
        }
    }

    private void CacheCampfireDefaults()
    {
        if (campfire == null)
            return;

        var emission = campfire.emission;
        var main = campfire.main;
        defaultEmissionRate = emission.rateOverTime;
        defaultStartSize = main.startSize;
        defaultStartColor = main.startColor;
        hasCachedCampfireDefaults = true;
    }

    IEnumerator GlowUp()
    {
        if (campfire == null)
        {
            AutoAssignReferences();
            CacheCampfireDefaults();
            if (campfire == null) yield break;
        }

        if (!hasCachedCampfireDefaults)
            CacheCampfireDefaults();

        if (!campfire.isPlaying)
            campfire.Play(true);

        // Intensify fire
        var emission = campfire.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(glowEmissionRate);
        var main = campfire.main;
        main.startSize = new ParticleSystem.MinMaxCurve(glowMinSize, glowMaxSize);
        main.startColor = new ParticleSystem.MinMaxGradient(glowColor);

        yield return new WaitForSeconds(glowDuration);

        // Return to normal
        if (hasCachedCampfireDefaults)
        {
            emission.rateOverTime = defaultEmissionRate;
            main.startSize = defaultStartSize;
            main.startColor = defaultStartColor;
        }
        else
        {
            emission.rateOverTime = new ParticleSystem.MinMaxCurve(normalEmissionRate);
            main.startSize = new ParticleSystem.MinMaxCurve(normalMinSize, normalMaxSize);
            main.startColor = Color.white;
        }

        glowCoroutine = null;
    }

    void TriggerEruption()
    {
        if (eruptionTriggered) return;
        eruptionTriggered = true;

        if (volcanoEruption != null) volcanoEruption.Play();
        if (volcanoAudio != null) volcanoAudio.Play();

        // Spawn fireballs in a burst from the volcano
        if (fireballPrefab != null)
        {
            Vector3 spawnPos = volcanoSpawnPoint != null ? volcanoSpawnPoint.position : transform.position;

            for (int i = 0; i < fireballCount; i++)
            {
                // Spread fireballs evenly in a circle + upward
                float angle = i * (360f / fireballCount);
                float rad = angle * Mathf.Deg2Rad;
                Vector3 direction = new Vector3(Mathf.Sin(rad), 1.2f, Mathf.Cos(rad)).normalized;

                GameObject fb = Instantiate(fireballPrefab, spawnPos, Quaternion.identity);
                Rigidbody rb = fb.GetComponent<Rigidbody>();
                if (rb != null)
                    rb.AddForce(direction * fireballForce, ForceMode.Impulse);
            }
        }
    }
}
