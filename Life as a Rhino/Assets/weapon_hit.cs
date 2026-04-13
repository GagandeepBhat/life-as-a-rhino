using System.Diagnostics;
using UnityEngine;

public class RhinoHitbox : MonoBehaviour
{
    private HealthBarController healthBar;

    private DeathTilt deathTilt;

    void Start()
    {
        deathTilt = GetComponentInParent<DeathTilt>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Weapon"))
        {
            if (healthBar != null)
            {
                healthBar.TakeDamage(10f);
            }
        }
    }
}