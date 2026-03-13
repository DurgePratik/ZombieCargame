using UnityEngine;

public class ZombieHit : MonoBehaviour
{
    ZombieRagdoll ragdoll;
    ZombieSpawner spawner;

    public GameObject bloodEffect;

    bool isDead = false;

    void Start()
    {
        ragdoll = GetComponent<ZombieRagdoll>();
        spawner = FindObjectOfType<ZombieSpawner>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            isDead = true;

            ragdoll.SetRagdoll(true);

            Instantiate(bloodEffect, transform.position, Quaternion.identity);

            FindObjectOfType<GameManager>().AddScore();

            ApplyImpactForce(collision);

            Invoke("RespawnZombie", Random.Range(2f,3f));
        }
    }

    void ApplyImpactForce(Collision collision)
    {
        Rigidbody[] bodies = GetComponentsInChildren<Rigidbody>();

        Vector3 force = collision.relativeVelocity * 1.5f;

        foreach (Rigidbody rb in bodies)
        {
            rb.AddForce(force, ForceMode.Impulse);
        }
    }

    void RespawnZombie()
    {
        spawner.SpawnZombie();
    }
}