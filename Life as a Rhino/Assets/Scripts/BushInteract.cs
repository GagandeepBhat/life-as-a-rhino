using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;

public class BushInteract : MonoBehaviour
{
    private bool playerNearby = false;
    private bool hasBeenEaten = false;

    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private InputActionReference leftTriggerAction;
    [SerializeField] private HealthBarController healthBar;
    [SerializeField] private float healthIncreaseAmount = 20f;
    [SerializeField] private float fadeDuration = 1f;

    private Renderer[] bushRenderers;
    private Collider[] bushColliders;

    void Start()
    {
        if (interactText != null)
            interactText.gameObject.SetActive(false);

        bushRenderers = GetComponentsInChildren<Renderer>();
        bushColliders = GetComponentsInChildren<Collider>();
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

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (interactText != null)
                interactText.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactText != null)
                interactText.gameObject.SetActive(false);
        }
    }
}