using UnityEngine;

namespace ExampleGame.Enemy
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyController : MonoBehaviour
    {
        [Header("Patrol")]
        [SerializeField] private float patrolSpeed = 2f;
        [SerializeField] private float patrolDistance = 4f;

        [Header("Chase")]
        [SerializeField] private float chaseSpeed = 4f;
        [SerializeField] private float detectionRange = 6f;
        [SerializeField] private float attackRange = 1f;
        [SerializeField] private int attackDamage = 10;
        [SerializeField] private float attackCooldown = 1f;

        private Rigidbody2D rb;
        private Transform player;
        private Vector2 patrolOrigin;
        private float patrolDirection = 1f;
        private float lastAttackTime;
        private EnemyState currentState = EnemyState.Patrol;

        private enum EnemyState { Patrol, Chase, Attack }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            patrolOrigin = transform.position;
        }

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }

        private void Update()
        {
            if (player == null) return;

            float distToPlayer = Vector2.Distance(transform.position, player.position);

            if (distToPlayer <= attackRange)
                currentState = EnemyState.Attack;
            else if (distToPlayer <= detectionRange)
                currentState = EnemyState.Chase;
            else
                currentState = EnemyState.Patrol;

            switch (currentState)
            {
                case EnemyState.Patrol: Patrol(); break;
                case EnemyState.Chase:  Chase();  break;
                case EnemyState.Attack: Attack(); break;
            }
        }

        private void Patrol()
        {
            float distFromOrigin = transform.position.x - patrolOrigin.x;
            if (Mathf.Abs(distFromOrigin) >= patrolDistance)
                patrolDirection *= -1f;

            rb.linearVelocity = new Vector2(patrolSpeed * patrolDirection, rb.linearVelocity.y);
            transform.localScale = new Vector3(patrolDirection, 1f, 1f);
        }

        private void Chase()
        {
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(chaseSpeed * dir, rb.linearVelocity.y);
            transform.localScale = new Vector3(dir, 1f, 1f);
        }

        private void Attack()
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

            if (Time.time - lastAttackTime < attackCooldown) return;

            lastAttackTime = Time.time;
            player.GetComponent<Player.PlayerHealth>()?.TakeDamage(attackDamage);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}
