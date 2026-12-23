using UnityEngine;
using UnityEngine.AI;

public class EnemyEnum : MonoBehaviour
{
    // Definición de los estados posibles del enemigo
    public enum EnemyState
    {
        Patrol,
        Chase,
        Attack
    }

    [Header("Estado Actual")]
    public EnemyState currentState = EnemyState.Patrol;

    [Header("Referencias")]
    [Tooltip("Arrastra aquí al jugador o déjalo vacío si tiene el Tag 'Player'")]
    public Transform player;
    private NavMeshAgent agent;

    [Header("Configuración de Visión (Cono)")]
    public float detectionRange = 10f;
    [Range(0, 360)]
    public float viewAngle = 90f;
    [Tooltip("Altura desde donde salen los 'ojos' del enemigo para evitar chocar con el suelo")]
    public float eyeHeight = 1.5f;
    [Tooltip("Selecciona las capas que bloquean la vista (Paredes, Muros, etc.)")]
    public LayerMask obstacleMask;

    [Header("Configuración de Ataque")]
    public float attackRange = 2f;
    public float timeBetweenAttacks = 1.5f;
    private float attackTimer;

    [Header("Configuración de Patrulla Libre")]
    public float patrolRadius = 8f;
    public float patrolWaitTime = 2f;
    private float patrolTimer;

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

        // 1. Evaluar condiciones para decidir el estado actual
        UpdateState();

        // 2. Ejecutar el comportamiento según el estado elegido
        switch (currentState)
        {
            case EnemyState.Patrol:
                Patrol();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;
        }
    }

    private void UpdateState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        bool canSee = CanSeePlayer(distanceToPlayer);

        if (distanceToPlayer <= attackRange && canSee)
        {
            currentState = EnemyState.Attack;
        }
        else if (distanceToPlayer <= detectionRange && canSee)
        {
            currentState = EnemyState.Chase;
        }
        else
        {
            currentState = EnemyState.Patrol;
        }
    }

    private bool CanSeePlayer(float distance)
    {
        // Calculamos la posición de los ojos para que el rayo no vaya a ras de suelo
        Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;
        Vector3 playerTarget = player.position + Vector3.up * eyeHeight;

        Vector3 directionToPlayer = (playerTarget - eyeOrigin).normalized;

        // 1. Comprobar si está dentro del ángulo del cono de visión
        if (Vector3.Angle(transform.forward, directionToPlayer) < viewAngle / 2f)
        {
            // 2. Lanzar un Raycast para verificar que NO haya paredes en medio
            if (!Physics.Raycast(eyeOrigin, directionToPlayer, distance, obstacleMask))
            {
                return true; // ¡Lo ve!
            }
        }

        return false; // Está fuera de ángulo o detrás de una pared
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
            PerformHit();
            attackTimer = 0f;
        }
    }

    private void PerformHit()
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

    // Dibuja los radios y el cono de visión en la escena al seleccionar al enemigo
    private void OnDrawGizmosSelected()
    {
        Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;

        // Rango de detección (Amarillo)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyeOrigin, detectionRange);

        // Líneas del cono de visión (Verde)
        Vector3 leftLine = DirectionFromAngle(-viewAngle / 2f);
        Vector3 rightLine = DirectionFromAngle(viewAngle / 2f);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(eyeOrigin, eyeOrigin + leftLine * detectionRange);
        Gizmos.DrawLine(eyeOrigin, eyeOrigin + rightLine * detectionRange);

        // Rango de ataque (Rojo)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // Radio de patrulla (Cian)
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, patrolRadius);
    }

    private Vector3 DirectionFromAngle(float angleInDegrees)
    {
        angleInDegrees += transform.eulerAngles.y;
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
