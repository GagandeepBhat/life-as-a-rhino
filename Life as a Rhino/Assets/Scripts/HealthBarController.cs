using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HealthBarController : MonoBehaviour
{

    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 50f;

    [SerializeField] private CameraShake cameraShake;
    [SerializeField] private float damagePerHit = 10f;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;

    private float currentHealth;

    private void Start()
    {
        currentHealth = startingHealth;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateColor();
    }

    public void AddHealth(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        UpdateColor();
    }

    public void RemoveHealth(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        UpdateColor();
    }

    private void UpdateColor()
    {
        if (fillImage == null) return;

        float percent = currentHealth / maxHealth;
        fillImage.color = Color.Lerp(Color.red, Color.green, percent);
    }

    // for testing only. update to be implemented with weapons later
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.oKey.wasPressedThisFrame)
        {
            RemoveHealth(damagePerHit);

            if (cameraShake != null)
                cameraShake.Shake();

            if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);
        }


    }

    public void TakeDamage(float amount)
    {
        RemoveHealth(amount);

        if (cameraShake != null)
            cameraShake.Shake();

        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);
    }
}

