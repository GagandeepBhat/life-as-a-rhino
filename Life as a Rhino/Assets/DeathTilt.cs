using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Reflection;

public class DeathTilt : MonoBehaviour
{
    public bool dead = false;
    public float speed = 60f;
    public float maxAngle = 60f;

    private float angle = 0f;

    public Image redOverlay;
    public TMP_Text gameOverText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        redOverlay.enabled = false;
        gameOverText.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (dead && angle < maxAngle)
        {
            redOverlay.enabled = true;
            gameOverText.enabled = true;
            float turn = speed * Time.deltaTime;
            transform.Rotate(0f,0f,turn);
            angle += turn;
        }
    }

    public void Die()
    {
        dead = true;
    }
}
