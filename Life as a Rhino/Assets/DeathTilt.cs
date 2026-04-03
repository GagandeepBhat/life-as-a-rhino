using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeathTilt : MonoBehaviour
{
    public bool dead = false;
    public float speed = 60f;
    public float maxAngle = 60f;

    private float angle = 0f;
    private Quaternion startRotation;

    public Image redOverlay;
    public TMP_Text gameOverText;

    void Start()
    {
        startRotation = transform.localRotation;

        if (redOverlay != null)
            redOverlay.enabled = false;

        if (gameOverText != null)
            gameOverText.enabled = false;
    }

    void Update()
    {
        if (dead && angle < maxAngle)
        {
            if (redOverlay != null)
                redOverlay.enabled = true;

            if (gameOverText != null)
                gameOverText.enabled = true;

            float turn = speed * Time.deltaTime;
            transform.Rotate(0f, 0f, turn);
            angle += turn;
        }
    }

    public void Die()
    {
        dead = true;
    }

    public void ResetTilt()
    {
        dead = false;
        angle = 0f;
        transform.localRotation = startRotation;

        if (redOverlay != null)
            redOverlay.enabled = false;

        if (gameOverText != null)
            gameOverText.enabled = false;
    }
}