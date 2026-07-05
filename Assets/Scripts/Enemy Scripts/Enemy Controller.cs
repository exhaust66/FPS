using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    PATROL,
    CHASE,
    ATTACK
}

public class EnemyController : MonoBehaviour
{
    private EnemyAnimator enemy_animator;
    private NavMeshAgent nav_agent;
    private EnemyState enemy_state;

    public float walk_speed = 0.5f;
    public float run_speed = 4f;
    public float chase_distance = 20f;

    private float current_chase_distance;
    public float attack_distance = 2.2f;
    public float chase_after_attack_distance = 2f;

    public float patrol_radius_min = 20f, patrol_radius_max = 60f;
    public float patrol_for_this_time = 15f;
    private float patrol_timer;

    public float wait_before_attack = 2f;
    private float attack_timer;

    private Transform target;
    public Transform attack_point;
    private EnemyAudio enemyAudio;

    private void Awake()
    {
        enemy_animator = GetComponent<EnemyAnimator>();
        nav_agent = GetComponent<NavMeshAgent>();
        target = GameObject.FindWithTag(Tags.PLAYER_TAG).transform;
    }

    private void Start()
    {
        enemyAudio = GetComponentInChildren<EnemyAudio>();
        enemy_state = EnemyState.PATROL;
        patrol_timer = patrol_for_this_time;
        attack_timer = wait_before_attack;
        current_chase_distance = chase_distance;
    }

    private void Update()
    {
        if (enemy_state == EnemyState.PATROL)
        {
            Patrol();
        }
        if (enemy_state == EnemyState.CHASE)
        {
            Chase();
        }
        if (enemy_state == EnemyState.ATTACK)
        {
            Attack();
        }
    }

    void Patrol()
    {
        nav_agent.isStopped = false;
        nav_agent.speed = walk_speed;

        patrol_timer += Time.deltaTime;

        if (patrol_timer > patrol_for_this_time)
        {
            SetNewRandomDestination();
            patrol_timer = 0f;
        }

        if (nav_agent.velocity.sqrMagnitude > 0)
        {
            enemy_animator.Walk(true);
        }
        else
        {
            enemy_animator.Walk(false);
        }

        if (Vector3.Distance(transform.position, target.position) <= chase_distance)
        {
            enemy_animator.Walk(false);
            enemy_state = EnemyState.CHASE;
            enemyAudio.PlayScreamSound();
        }
    }

    void Chase()
    {
        nav_agent.isStopped = false;
        nav_agent.speed = run_speed;
        nav_agent.SetDestination(target.position);

        if (nav_agent.velocity.sqrMagnitude > 0)
        {
            enemy_animator.Run(true);
        }
        else
        {
            enemy_animator.Run(false);
        }

        if (Vector3.Distance(transform.position, target.position) <= attack_distance)
        {
            enemy_animator.Run(false);
            enemy_animator.Walk(false);

            nav_agent.ResetPath();
            nav_agent.velocity = Vector3.zero;
            nav_agent.isStopped = true;

            enemy_state = EnemyState.ATTACK;

            if (chase_distance != current_chase_distance)
            {
                chase_distance = current_chase_distance;
            }
        }
        else if (Vector3.Distance(transform.position, target.position) > chase_distance)
        {
            enemy_animator.Run(false);
            enemy_state = EnemyState.PATROL;
            patrol_timer = patrol_for_this_time;

            if (chase_distance != current_chase_distance)
            {
                chase_distance = current_chase_distance;
            }
        }
    }

    void Attack()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }

        attack_timer += Time.deltaTime;

        if (attack_timer > wait_before_attack)
        {
            enemy_animator.Attack();
            attack_timer = 0;
            enemyAudio.PlayAttackSound();
        }

        if (Vector3.Distance(transform.position, target.position) > attack_distance + chase_after_attack_distance)
        {
            enemy_state = EnemyState.CHASE;
        }
    }

    void SetNewRandomDestination()
    {
        float rand_radius = UnityEngine.Random.Range(patrol_radius_min, patrol_radius_max);
        Vector3 randDir = UnityEngine.Random.insideUnitSphere * rand_radius;
        randDir += transform.position;

        NavMeshHit navHit;
        NavMesh.SamplePosition(randDir, out navHit, rand_radius, -1);
        nav_agent.SetDestination(navHit.position);
    }

    void TurnOnAttackPoint()
    {
        attack_point.gameObject.SetActive(true);
    }

    void TurnOffAttackPoint()
    {
        if (attack_point.gameObject.activeSelf)
        {
            attack_point.gameObject.SetActive(false);
        }
    }

    public EnemyState enemyState { get; set; }
}
