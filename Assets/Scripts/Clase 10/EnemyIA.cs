using UnityEngine;
using UnityEngine.AI;

public class EnemyIA : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí al jugador o déjalo vacío si tiene el Tag 'Player'")]
    public Transform player;
    private NavMeshAgent agent;

    [Header("Distancias de Detección")]
    public float detectionRange = 10f;
    public float attackRange = 2f;

    [Header("Configuración de Patrulla Libre")]
    public float patrolRadius = 8f;
    public float patrolWaitTime = 2f;
    private float patrolTimer;

    [Header("Configuración de Ataque")]
    public float timeBetweenAttacks = 1.5f;
    private float attackTimer;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Busca al jugador automáticamente por Tag si no se asignó en el Inspector
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        // Inicia buscando el primer punto de patrulla
        patrolTimer = patrolWaitTime;
    }

    private void Update()
    {
        if (player == null) return;

        // Calculamos la distancia hacia el jugador
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Máquina de estados básica
        if (distanceToPlayer <= attackRange)
        {
            Attack();
        }
        else if (distanceToPlayer <= detectionRange)
        {
            Chase();
        }
        else
        {
            Patrol();
        }
    }

    private void Patrol()
    {
        agent.isStopped = false;

        // Si ya llegó a su destino (o está muy cerca)
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            patrolTimer += Time.deltaTime;

            if (patrolTimer >= patrolWaitTime)
            {
                Vector3 newDestination = GetRandomNavMeshPoint(transform.position, patrolRadius);
                agent.SetDestination(newDestination);
                patrolTimer = 0f;
            }
        }
    }

    private void Chase()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void Attack()
    {
        // Detenemos el movimiento para que no empuje al jugador mientras ataca
        agent.isStopped = true;

        // Hacemos que el enemigo mire hacia el jugador suavemente (solo en el eje horizontal)
        Vector3 lookDirection = (player.position - transform.position).normalized;
        lookDirection.y = 0;

        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
        }

        // Control de cadencia de ataque
        attackTimer += Time.deltaTime;
        if (attackTimer >= timeBetweenAttacks)
        {
            PerformAttack();
            attackTimer = 0f;
        }
    }

    private void PerformAttack()
    {
        // Aquí conectas tu lógica de daño o animación
        Debug.Log("El enemigo ataca al jugador");

        // Ejemplo si tu jugador tiene un script de vida:
        // player.GetComponent<PlayerHealth>()?.TakeDamage(10);
    }

    // Genera un punto aleatorio válido dentro de la malla de navegación (NavMesh)
    private Vector3 GetRandomNavMeshPoint(Vector3 origin, float radius)
    {
        Vector3 randomDirection = Random.insideUnitSphere * radius;
        randomDirection += origin;

        // NavMesh.SamplePosition asegura que el punto elegido sea caminable
        if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, radius, NavMesh.AllAreas))
        {
            return hit.position;
        }

        return origin;
    }

    // Dibuja los radios en la vista de Escena para ajustar fácilmente
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
    }
}
