using UnityEngine;
using UnityEngine.InputSystem;

public class BushInteract : MonoBehaviour
{
    private bool playerNearby = false;

    [SerializeField] private GameObject interactText;
    [SerializeField] private HealthBarController healthBar;
    [SerializeField] private float healthRestored = 20f;

    void Start()
    {
        if (interactText != null)
            interactText.SetActive(false);
    }

    void Update()
    {
        if (playerNearby)
        {
            if (interactText != null)
                interactText.SetActive(true);

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (healthBar != null)
                    healthBar.AddHealth(healthRestored);

                if (interactText != null)
                    interactText.SetActive(false);

                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (interactText != null)
                interactText.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactText != null)
                interactText.SetActive(false);
        }
    }
}