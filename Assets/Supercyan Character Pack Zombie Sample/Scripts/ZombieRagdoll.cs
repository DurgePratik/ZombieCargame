using UnityEngine;

public class ZombieRagdoll : MonoBehaviour
{
    Rigidbody[] rigidbodies;
    Animator animator;

    void Start()
    {
        rigidbodies = GetComponentsInChildren<Rigidbody>();
        animator = GetComponent<Animator>();

        SetRagdoll(false);
    }

    public void SetRagdoll(bool state)
    {
        foreach (Rigidbody rb in rigidbodies)
        {
            rb.isKinematic = !state;
        }

        if (animator != null)
            animator.enabled = !state;
    }
}