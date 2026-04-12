using UnityEngine;
using System.Collections;

public class Trap : MonoBehaviour
{
    public Animator animator;
    public float delayBeforeDeath = 0.4f;
    private bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (isTriggered)
            return;

        isTriggered = true;
        if (other.CompareTag("Player"))
        {
            DeathTilt deathTilt = other.GetComponentInParent<DeathTilt>();
            if (deathTilt != null)
            {
                if (animator != null)
                {
                    animator.SetTrigger("TriggerClose");
                }
                StartCoroutine(KillPlayerAfterDelay(deathTilt));
            }
        }
    }

    private IEnumerator KillPlayerAfterDelay(DeathTilt deathTilt)
    {
        yield return new WaitForSeconds(delayBeforeDeath);
        deathTilt.Die();
    }
}
