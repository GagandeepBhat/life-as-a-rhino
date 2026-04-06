using UnityEngine;
using UnityEngine.UI;

public class EnergyBarController : MonoBehaviour
{
    [SerializeField] private Slider energySlider;
    [SerializeField] private Image fillImage;

    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float durationSeconds = 120f;

    [SerializeField] private DeathTilt deathTilt;

    private float currentEnergy;
    private bool isDead = false;
    private bool isDraining = true;

    private void Start()
    {
        currentEnergy = maxEnergy;

        if (energySlider != null)
        {
            energySlider.minValue = 0f;
            energySlider.maxValue = maxEnergy;
            energySlider.value = currentEnergy;
        }

        UpdateColor();
    }

    private void Update()
    {
        if (isDead || !isDraining)
            return;

        float drainPerSecond = maxEnergy / durationSeconds;

        currentEnergy -= drainPerSecond * Time.deltaTime;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);

        if (energySlider != null)
            energySlider.value = currentEnergy;

        UpdateColor();

        if (currentEnergy <= 0f)
        {
            TriggerDeath();
        }
    }

    public void SetEnergyToMax()
    {
        if (isDead)
            return;

        currentEnergy = maxEnergy;

        if (energySlider != null)
            energySlider.value = currentEnergy;

        UpdateColor();
    }

    public void PauseDrain()
    {
        isDraining = false;
    }

    public void ResumeDrain()
    {
        if (!isDead)
            isDraining = true;
    }

    private void TriggerDeath()
    {
        if (isDead)
            return;

        isDead = true;
        isDraining = false;

        if (deathTilt != null)
        {
            deathTilt.Die();
        }
        else
        {
            Debug.LogWarning("EnergyBarController: DeathTilt reference is missing.");
        }
    }

    private void UpdateColor()
    {
        if (fillImage == null)
            return;

        float percent = currentEnergy / maxEnergy;

        if (percent > 0.6f)
        {
            fillImage.color = Color.green;
        }
        else if (percent > 0.3f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }
}