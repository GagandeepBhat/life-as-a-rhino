using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    [SerializeField] private float duration = 0.2f;
    [SerializeField] private float positionMagnitude = 0.05f;
    [SerializeField] private float rotationMagnitude = 2f;

    private Vector3 originalPos;
    private Quaternion originalRot;
    private Coroutine shakeRoutine;

    private void Awake()
    {
        originalPos = transform.localPosition;
        originalRot = transform.localRotation;
    }

    public void Shake()
    {
        ResetTransform();

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        shakeRoutine = StartCoroutine(ShakeCoroutine());
    }

    private IEnumerator ShakeCoroutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector3 offset = new Vector3(
                Random.Range(-positionMagnitude, positionMagnitude),
                Random.Range(-positionMagnitude, positionMagnitude),
                0f
            );

            transform.localPosition = originalPos + offset;

            float rotX = Random.Range(-rotationMagnitude, rotationMagnitude);
            float rotY = Random.Range(-rotationMagnitude, rotationMagnitude);

            transform.localRotation = originalRot * Quaternion.Euler(rotX, rotY, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        ResetTransform();
        shakeRoutine = null;
    }

    private void ResetTransform()
    {
        transform.localPosition = originalPos;
        transform.localRotation = originalRot;
    }
}