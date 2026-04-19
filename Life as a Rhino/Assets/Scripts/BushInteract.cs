using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class BushInteract : MonoBehaviour
{
    private bool playerNearby = false;
    private bool hasBeenEaten = false;
    private Transform playerTransform;

    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private InputActionReference leftTriggerAction;
    [SerializeField] private HealthBarController healthBar;
    [SerializeField] private float healthIncreaseAmount = 20f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private ParticleSystem eatParticles;
    [SerializeField] private Vector3 particleOffset = new Vector3(0f, 1f, 0.75f);
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 0.12f;

    private Renderer[] bushRenderers;
    private Collider[] bushColliders;
    private Vector3 originalLocalPosition;

    void Start()
    {
        if (interactText != null)
            interactText.gameObject.SetActive(false);

        bushRenderers = GetComponentsInChildren<Renderer>();
        bushColliders = GetComponentsInChildren<Collider>();
        originalLocalPosition = transform.localPosition;
    }

    void Update()
    {
        if (!playerNearby || hasBeenEaten)
            return;

        if (interactText != null)
            interactText.gameObject.SetActive(true);

        if (leftTriggerAction != null &&
            leftTriggerAction.action != null &&
            leftTriggerAction.action.WasPressedThisFrame())
        {
            EatBush();
        }
    }

    void EatBush()
    {
        hasBeenEaten = true;

        if (interactText != null)
            interactText.gameObject.SetActive(false);

        if (healthBar != null)
            healthBar.AddHealth(healthIncreaseAmount);

        PlayEatParticles();
        StartCoroutine(ShakeBush());

        foreach (Collider col in bushColliders)
        {
            col.enabled = false;
        }

        StartCoroutine(FadeAndDestroy());
    }

    IEnumerator FadeAndDestroy()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            foreach (Renderer rend in bushRenderers)
            {
                foreach (Material mat in rend.materials)
                {
                    if (mat.HasProperty("_Color"))
                    {
                        Color color = mat.color;
                        color.a = alpha;
                        mat.color = color;
                    }
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        foreach (Renderer rend in bushRenderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color color = mat.color;
                    color.a = 0f;
                    mat.color = color;
                }
            }
        }

        Destroy(gameObject);
    }

    IEnumerator ShakeBush()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 shakeOffset = Random.insideUnitCircle * shakeStrength;
            transform.localPosition = originalLocalPosition + new Vector3(shakeOffset.x, 0f, shakeOffset.y);

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPosition;
    }

    void PlayEatParticles()
    {
        if (eatParticles == null)
            return;

        Vector3 spawnPosition = transform.position + particleOffset;
        Quaternion spawnRotation = eatParticles.transform.rotation;

        if (playerTransform != null)
        {
            spawnPosition = playerTransform.position + playerTransform.TransformDirection(particleOffset);

            Vector3 flatForward = playerTransform.forward;
            flatForward.y = 0f;
            if (flatForward.sqrMagnitude > 0.001f)
            {
                spawnRotation = Quaternion.LookRotation(flatForward.normalized);
            }
        }

        ParticleSystem spawnedParticles = Instantiate(
            eatParticles,
            spawnPosition,
            spawnRotation);

        spawnedParticles.Play();
        Destroy(spawnedParticles.gameObject, spawnedParticles.main.duration + spawnedParticles.main.startLifetime.constantMax);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            playerTransform = other.transform;

            if (interactText != null)
                interactText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            if (playerTransform == other.transform)
                playerTransform = null;

            if (interactText != null)
                interactText.gameObject.SetActive(false);
        }
    }
}
