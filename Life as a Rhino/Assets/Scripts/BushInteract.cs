using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class BushInteract : MonoBehaviour
{
    bool playerNearby = false;

    [SerializeField] private TextMeshProUGUI interactText;

    void Start()
    {
        if (interactText != null)
            interactText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (playerNearby)
        {
            if (interactText != null)
                interactText.gameObject.SetActive(true);

            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (interactText != null)
                    interactText.gameObject.SetActive(false);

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