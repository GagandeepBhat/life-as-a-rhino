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

    private void OnEnable()
    {
        if (leftTriggerAction != null && leftTriggerAction.action != null)
            leftTriggerAction.action.Enable();
    }

    private void OnDisable()
    {
        if (leftTriggerAction != null && leftTriggerAction.action != null)
            leftTriggerAction.action.Disable();
    }

    private void Start()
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

    private void Update()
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

    private IEnumerator UseMudRoutine()
    {
        isUsingMud = true;

        if (interactText != null)
            interactText.gameObject.SetActive(false);

        if (sleepText != null)
            sleepText.gameObject.SetActive(true);

        if (energyBar != null)
            energyBar.PauseDrain();

        if (deathTilt != null)
            deathTilt.StartSleepTilt();

        if (locomotionToDisable != null)
        {
            foreach (Behaviour locomotion in locomotionToDisable)
            {
                if (locomotion != null)
                    locomotion.enabled = false;
            }
        }

        if (blackScreenImage != null)
        {
            Color c = blackScreenImage.color;
            c.a = 1f;
            blackScreenImage.color = c;
        }

        yield return new WaitForSeconds(sleepDuration);

        if (energyBar != null)
        {
            energyBar.SetEnergyToMax();
            energyBar.ResumeDrain();
        }

        if (blackScreenImage != null)
        {
            Color c = blackScreenImage.color;
            c.a = 0f;
            blackScreenImage.color = c;
        }

        if (sleepText != null)
            sleepText.gameObject.SetActive(false);

        if (deathTilt != null)
            deathTilt.ResetTilt();

        if (locomotionToDisable != null)
        {
            foreach (Behaviour locomotion in locomotionToDisable)
            {
                if (locomotion != null)
                    locomotion.enabled = true;
            }
        }

        isUsingMud = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (interactText != null && !isUsingMud)
                interactText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactText != null)
                interactText.gameObject.SetActive(false);
        }
    }
}