using UnityEngine;
using UnityEngine.UI;

public class EnergyBarController : MonoBehaviour
{
    [SerializeField] private Slider energySlider;
    [SerializeField] private Image fillImage;

    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float durationSeconds = 120f;

    private float currentEnergy;

    private void Start()
    {
        currentEnergy = maxEnergy;

        energySlider.minValue = 0f;
        energySlider.maxValue = maxEnergy;
        energySlider.value = currentEnergy;
    }

    private void Update()
    {
        float drainPerSecond = maxEnergy / durationSeconds;

        currentEnergy -= drainPerSecond * Time.deltaTime;
        currentEnergy = Mathf.Clamp(currentEnergy, 0f, maxEnergy);

        energySlider.value = currentEnergy;

        UpdateColor();
    }

    public void SetEnergyToMax()
    {
        currentEnergy = maxEnergy;
        energySlider.value = currentEnergy;
        UpdateColor();
    }

    private void UpdateColor()
    {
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