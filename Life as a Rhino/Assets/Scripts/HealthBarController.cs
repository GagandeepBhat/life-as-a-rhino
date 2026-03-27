using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{

    [SerializeField] private Slider healthSlider;
    [SerializeField] private Image fillImage;

    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float startingHealth = 50f;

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
}