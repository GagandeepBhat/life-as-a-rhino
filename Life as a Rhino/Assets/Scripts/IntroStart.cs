using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class IntroStart : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "SavannahScene";
    [SerializeField] private InputActionReference leftTriggerAction;

    private bool hasStarted = false;

    private void OnEnable()
    {
        if (leftTriggerAction != null)
            leftTriggerAction.action.Enable();
    }

    private void OnDisable()
    {
        if (leftTriggerAction != null)
            leftTriggerAction.action.Disable();
    }

    private void Update()
    {
        if (hasStarted) return;
        if (leftTriggerAction == null) return;

        if (leftTriggerAction.action.WasPressedThisFrame())
        {
            StartGame();
        }
    }

    private void StartGame()
    {
        if (hasStarted) return;

        hasStarted = true;
        SceneManager.LoadScene(sceneToLoad);
    }
}