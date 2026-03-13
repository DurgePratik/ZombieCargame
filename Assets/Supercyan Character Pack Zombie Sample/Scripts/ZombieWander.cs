using UnityEngine;

public class ZombieWander : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public float changeDirectionTime = 3f;
    public float wanderRange = 10f;

    private Vector3 targetPosition;

    void Start()
    {
        ChooseNewDirection();
        InvokeRepeating("ChooseNewDirection", changeDirectionTime, changeDirectionTime);
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        transform.LookAt(targetPosition);
    }

    void ChooseNewDirection()
    {
        Vector3 randomDirection = new Vector3(
            Random.Range(-wanderRange, wanderRange),
            0,
            Random.Range(-wanderRange, wanderRange)
        );

        targetPosition = transform.position + randomDirection;
    }
}