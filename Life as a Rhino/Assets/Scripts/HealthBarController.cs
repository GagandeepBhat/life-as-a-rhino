using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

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

    [SerializeField] private DeathTilt deathTilt;

    private float currentHealth;
    private bool isDead = false;

    private void Start()
    {
        currentHealth = Mathf.Clamp(startingHealth, 0f, maxHealth);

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
        if (isDead)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        UpdateColor();
    }

    public void RemoveHealth(float amount)
    {
        if (isDead)
            return;

        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        UpdateColor();

        if (currentHealth <= 0f)
        {
            TriggerDeath();
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead)
            return;

        RemoveHealth(amount);

        if (currentHealth <= 0f){
            TriggerDeath();
        }

        else{
            if (cameraShake != null)
                cameraShake.Shake();

            if (audioSource != null && hitSound != null)
                audioSource.PlayOneShot(hitSound);
        }
    }

    private void TriggerDeath()
    {
        if (isDead)
            return;

        isDead = true;

        if (deathTilt != null)
        {
            deathTilt.Die();
        }
        else
        {
            Debug.LogWarning("HealthBarController: DeathTilt reference is missing.");
        }
    }

    private void UpdateColor()
    {
        if (fillImage == null)
            return;

        float percent = currentHealth / maxHealth;
        fillImage.color = Color.Lerp(Color.red, Color.green, percent);
    }

    // testing only
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.oKey.wasPressedThisFrame)
        {
            TakeDamage(damagePerHit);
        }
    }
}