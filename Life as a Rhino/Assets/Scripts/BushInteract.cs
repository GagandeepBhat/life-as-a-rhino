using UnityEngine;
using UnityEngine.InputSystem;

public class BushInteract : MonoBehaviour
{
    bool playerNearby = false;
    public AudioClip biteSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (playerNearby && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (audioSource != null && biteSound != null)
            {
                audioSource.PlayOneShot(biteSound);
                Destroy(gameObject, biteSound.length);
            }
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}