using System.Diagnostics;
using UnityEngine;

public class RhinoHitbox : MonoBehaviour
{
    private DeathTilt deathTilt;

    void Start()
    {
        deathTilt = GetComponentInParent<DeathTilt>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Weapon"))
        {
            if (deathTilt != null)
            {
                deathTilt.Die();
            }
        }
    }
}