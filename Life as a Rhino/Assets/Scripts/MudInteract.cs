using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class MudInteract : MonoBehaviour
{
    private bool playerNearby = false;
    private bool isUsingMud = false;

    [SerializeField] private TextMeshProUGUI interactText;
    [SerializeField] private TextMeshProUGUI sleepText;

    [SerializeField] private InputActionReference leftTriggerAction;
    [SerializeField] private EnergyBarController energyBar;

    [SerializeField] private float sleepDuration = 2f;

    [SerializeField] private Image blackScreenImage;

    [SerializeField] private Behaviour[] locomotionToDisable;

    [SerializeField] private DeathTilt deathTilt;

    void Start()
    {
        if (interactText != null)
            interactText.gameObject.SetActive(false);

        if (sleepText != null)
            sleepText.gameObject.SetActive(false);

        if (blackScreenImage != null)
        {
            blackScreenImage.gameObject.SetActive(true);
            Color c = blackScreenImage.color;
            c.a = 0f;
            blackScreenImage.color = c;
        }

        if (deathTilt != null)
            deathTilt.ResetTilt();
    }

    void Update()
    {
        if (!playerNearby || isUsingMud)
            return;

        if (interactText != null)
            interactText.gameObject.SetActive(true);

        if (leftTriggerAction != null &&
            leftTriggerAction.action != null &&
            leftTriggerAction.action.WasPressedThisFrame())
        {
            StartCoroutine(UseMudRoutine());
        }
    }

    IEnumerator UseMudRoutine()
    {
        isUsingMud = true;

        if (interactText != null)
            interactText.gameObject.SetActive(false);

        foreach (var loco in locomotionToDisable)
        {
            if (loco != null)
                loco.enabled = false;
        }

        if (blackScreenImage != null)
        {
            Color c = blackScreenImage.color;
            c.a = 1f;
            blackScreenImage.color = c;
        }

        if (sleepText != null)
            sleepText.gameObject.SetActive(true);

        if (energyBar != null)
            energyBar.SetEnergyToMax();

        if (deathTilt != null)
            deathTilt.Die();

        yield return new WaitForSeconds(sleepDuration);

        if (sleepText != null)
            sleepText.gameObject.SetActive(false);

        if (blackScreenImage != null)
        {
            Color c = blackScreenImage.color;
            c.a = 0f;
            blackScreenImage.color = c;
        }

        if (deathTilt != null)
            deathTilt.ResetTilt();

        foreach (var loco in locomotionToDisable)
        {
            if (loco != null)
                loco.enabled = true;
        }

        isUsingMud = false;

        if (playerNearby && interactText != null)
            interactText.gameObject.SetActive(true);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (!isUsingMud && interactText != null)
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