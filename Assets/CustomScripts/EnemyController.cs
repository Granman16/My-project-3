using System.Collections;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
public class EnemyController : MonoBehaviour
{
    private enum State
    {
        Patrol,
        Chase,
        Attacking,
        Init
    }

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

    [Header("References")]
    [SerializeField] private Transform[] patrolPoints;
    [Tooltip("Leave empty to find the object tagged 'Player' automatically.")]
    [SerializeField] private Transform player;

    [Header("Patrol")]
    [SerializeField] private float patrolWaitTime = 1f;
    [FormerlySerializedAs("StopAtDistance")]
    [SerializeField] private float stopAtDistance = 0.5f;

    [Header("Chase")]
    [Tooltip("Starts chasing when the player is closer than this.")]
    [SerializeField] private float detectionRange = 10f;
    [Tooltip("Horizontal field of view in degrees.")]
    [Range(0f, 360f)]
    [SerializeField] private float fieldOfView = 120f;
    [Tooltip("Gives up and returns to patrol when the player is farther than this.")]
    [SerializeField] private float loseRange = 18f;
    [Tooltip("How close the enemy gets to the player before stopping.")]
    [SerializeField] private float chaseStopDistance = 1.5f;
    [SerializeField] private bool requireLineOfSight = true;
    [Tooltip("Layers that block vision (walls, terrain). Don't include the enemy's own layer.")]
    [SerializeField] private LayerMask visionBlockers = ~0;
    [SerializeField] private float eyeHeight = 1.5f;

    [Header("Attacking")]
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private float attackDamageDelay = 0.3f;
    [SerializeField] private Animator attackAnimator;
    [SerializeField] private string attackTrigger = "Attack";

    private Coroutine _attackRoutine;


    private NavMeshAgent _agent;
    private Animator _animator;
    private State _state = State.Init;
    private int _currentPatrolIndex;
    private bool _isWaiting;
    private bool _isAttacking;

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        if (attackAnimator == null)
            attackAnimator = _animator;

        if (attackAnimator == null)
            attackAnimator = _animator;

        if (player == null)
        {
            GameObject found = GameObject.FindGameObjectWithTag("Player");

            if (found != null)
                player = found.transform;
            else
                Debug.LogWarning(
                    $"{name}: no object tagged 'Player' found.",
                    this);
        }

        lodGroup = GetComponent<LODGroup>();
        Debug.Log("LODgroup: " + lodGroup);
    }

    private void Start()
    {
        _agent.autoBraking = true;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        _isWaiting = false;
        _attackRoutine = null;

        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
            _agent.isStopped = true;
    }

    private void OnEnable()
    {
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
            _agent.isStopped = true;
    }

    private void OnEnable()
    {
        if (_agent != null && _agent.isActiveAndEnabled && _agent.isOnNavMesh)
            _agent.isStopped = false;

        _agent.isStopped = false;
    }

    private void Update()
    {
        if (!_agent.isOnNavMesh) return;

        UpdateState();

        switch (_state)
        {
            case State.Patrol:
                Patrol();
                break;

            case State.Chase:
                Chase();
                break;

            case State.Attacking:
                Attack();
                break;
        }

        UpdateAnimations();
    }

    // ---------- State switching ----------

    private void UpdateState()
    {
        if (_state == State.Init)
            StartPatrol();

        if (player == null)
        {
            if (_state == State.Chase) StartPatrol();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (_state == State.Patrol && distanceToPlayer <= detectionRange && CanSeePlayer())
            StartChase();
        else if (_state == State.Chase && distanceToPlayer > loseRange)
            StartPatrol();
        
        if (_state == State.Init)
            StartPatrol();
    }

    private void StartChase()
    {
        StopAllCoroutines();          // cancel any patrol wait in progress
        _attackRoutine = null;
        _isWaiting = false;
        _agent.isStopped = false;
        _agent.stoppingDistance = chaseStopDistance;
        _state = State.Chase;
    }

    private void StartPatrol()
    {
        _state = State.Patrol;
        _isWaiting = false;
        _agent.isStopped = false;

        // Stop a bit before the arrival threshold so the agent brakes into it
        // instead of overshooting and circling the point.
        _agent.stoppingDistance = stopAtDistance * 0.5f;
        GoToNextPatrolPoint();
    }

    // ---------- Patrol ----------

    private void Patrol()
    {
        if (_isWaiting || !HasPatrolPoints()) return;

        if (!_agent.pathPending && _agent.remainingDistance <= stopAtDistance)
            StartCoroutine(WaitAtPatrolPoint());
    }

    private IEnumerator WaitAtPatrolPoint()
    {
        _isWaiting = true;
        _agent.isStopped = true;

        yield return new WaitForSeconds(patrolWaitTime);

        _agent.isStopped = false;
        GoToNextPatrolPoint();
        _isWaiting = false;
    }

    private void GoToNextPatrolPoint()
    {
        if (!HasPatrolPoints()) return;

        // Skip empty slots in the array instead of throwing.
        for (int i = 0; i < patrolPoints.Length; i++)
        {
            Transform point = patrolPoints[_currentPatrolIndex];
            _currentPatrolIndex = (_currentPatrolIndex + 1) % patrolPoints.Length;

            if (point != null)
            {
                _agent.SetDestination(point.position);
                return;
            }
        }
    }

    private bool HasPatrolPoints()
    {
        return patrolPoints != null && patrolPoints.Length > 0;
    }

    // ---------- Chase ----------

    // The agent stops turning once it reaches its stopping distance,
    // so keep facing the player manually when close.
    private void Chase()
    {
        _agent.SetDestination(player.position);

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position);

        if (distanceToPlayer <= attackRange)
        {
            _state = State.Attacking;
            _agent.isStopped = true;

            if (_attackRoutine == null)
                _attackRoutine = StartCoroutine(AttackLoop());

            return;
        }

        if (!_agent.pathPending &&
            _agent.remainingDistance <= chaseStopDistance)
        {
            FacePlayer();
        }
    }

    private void Attack()
    {
        if (player == null)
        {
            StartPatrol();
            return;
        }

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position);

        if (distanceToPlayer > attackRange)
        {
            _state = State.Chase;
            _agent.isStopped = false;
            return;
        }

        _agent.isStopped = true;
        FacePlayer();

        if (_attackRoutine == null)
            _attackRoutine = StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        while (player != null &&
               _state == State.Attacking &&
               Vector3.Distance(transform.position, player.position)
                   <= attackRange)
        {
            ControlVitals vitals =
                player.GetComponentInParent<ControlVitals>();

            if (vitals == null)
            {
                Debug.LogWarning(
                    "The player does not have a ControlVitals component.",
                    player);

                break;
            }

            attackAnimator.SetTrigger(attackTrigger);

            yield return new WaitForSeconds(attackDamageDelay);

            if (player != null &&
                Vector3.Distance(transform.position, player.position)
                    <= attackRange)
            {
                vitals.TakeDamage(attackDamage);
            }

            yield return new WaitForSeconds(attackCooldown);
        }

        _attackRoutine = null;

        if (player != null && _state == State.Attacking)
        {
            _state = State.Chase;
            _agent.isStopped = false;
        }
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            10f * Time.deltaTime);
    }

    private IEnumerator AttackLoop()
    {
        while (player != null &&
               _state == State.Attacking &&
               Vector3.Distance(transform.position, player.position)
                   <= attackRange)
        {
            ControlVitals vitals =
                player.GetComponentInParent<ControlVitals>();

            if (vitals == null)
            {
                Debug.LogWarning(
                    "The player does not have a ControlVitals component.",
                    player);

                break;
            }

            attackAnimator.SetTrigger(attackTrigger);

            yield return new WaitForSeconds(attackDamageDelay);

            if (player != null &&
                Vector3.Distance(transform.position, player.position)
                    <= attackRange)
            {
                vitals.TakeDamage(attackDamage);
            }

            yield return new WaitForSeconds(attackCooldown);
        }

        _attackRoutine = null;

        if (player != null && _state == State.Attacking)
        {
            _state = State.Chase;
            _agent.isStopped = false;
        }
    }

    private void FacePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            10f * Time.deltaTime);
    }
    private bool CanSeePlayer()
    {
        if (!requireLineOfSight) return true;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * (eyeHeight * 0.5f);
        Vector3 direction = target - eye;

        if (Physics.Raycast(eye, direction.normalized, out RaycastHit hit, direction.magnitude,
                visionBlockers, QueryTriggerInteraction.Ignore))
        {
            // Visible only if the first thing hit is the player (or part of it).
            return hit.transform == player || hit.transform.IsChildOf(player);
        }

        return true; // nothing in the way
    }

    // ---------- Animation ----------

    private void UpdateAnimations()
    {
        bool isWalking = _agent.velocity.sqrMagnitude > 0.01f;
        _animator.SetBool(IsWalkingHash, isWalking);
    }

    // ---------- Debug ----------

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}