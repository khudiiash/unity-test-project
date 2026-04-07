using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyPatrolAI : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float waitTimeAtPoint = 2f;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float fieldOfViewAngle = 120f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 6f;
    [SerializeField] private float patrolSpeed = 3f;
    [SerializeField] private float attackRange = 2f;

    private NavMeshAgent _agent;
    private Transform _player;
    private int _currentPatrolIndex = 0;
    private bool _isWaiting = false;
    private bool _isChasing = false;
    private float _defaultStoppingDistance;

    private enum State { Patrol, Chase, Attack, Return }
    private State _currentState = State.Patrol;

    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _defaultStoppingDistance = _agent.stoppingDistance;
        _player = FindObjectOfType<PlayerController>().transform;

        if (patrolPoints.Length > 0)
            _agent.SetDestination(patrolPoints[0].position);
    }

    private void Update()
    {
        switch (_currentState)
        {
            case State.Patrol:
                Patrol();
                CheckForPlayer();
                break;
            case State.Chase:
                ChasePlayer();
                break;
            case State.Attack:
                AttackPlayer();
                break;
            case State.Return:
                ReturnToPatrol();
                break;
        }
    }

    private void Patrol()
    {
        if (patrolPoints.Length == 0) return;

        _agent.speed = patrolSpeed;

        if (_agent.remainingDistance < 0.5f && !_isWaiting)
        {
            StartCoroutine(WaitAtPoint());
        }
    }

    private IEnumerator WaitAtPoint()
    {
        _isWaiting = true;
        yield return new WaitForSeconds(waitTimeAtPoint);

        _currentPatrolIndex++;
        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);

        _isWaiting = false;
    }

    private void CheckForPlayer()
    {
        if (_player == null) return;

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance <= detectionRange)
        {
            Vector3 directionToPlayer = (_player.position - transform.position).normalized;
            float angle = Vector3.Angle(transform.forward, directionToPlayer);

            if (angle < fieldOfViewAngle)
            {
                RaycastHit hit;
                if (Physics.Raycast(transform.position + Vector3.up, directionToPlayer, out hit, detectionRange))
                {
                    if (((1 << hit.collider.gameObject.layer) & obstacleLayer) == 0)
                    {
                        StartChasing();
                    }
                }
            }
        }
    }

    private void StartChasing()
    {
        _currentState = State.Chase;
        _agent.speed = chaseSpeed;
        _agent.stoppingDistance = attackRange;
    }

    private void ChasePlayer()
    {
        if (_player == null)
        {
            _currentState = State.Return;
            return;
        }

        _agent.SetDestination(_player.position);

        float distance = Vector3.Distance(transform.position, _player.position);

        if (distance <= attackRange)
        {
            _currentState = State.Attack;
        }
        else if (distance > detectionRange * 1.5f)
        {
            _currentState = State.Return;
            _agent.stoppingDistance = _defaultStoppingDistance;
        }
    }

    private void AttackPlayer()
    {
        _agent.isStopped = true;
        transform.LookAt(_player);

        float distance = Vector3.Distance(transform.position, _player.position);
        if (distance > attackRange * 1.2f)
        {
            _currentState = State.Chase;
        }
    }

    private void ReturnToPatrol()
    {
        _agent.speed = patrolSpeed;

        if (patrolPoints.Length == 0) return;

        _agent.SetDestination(patrolPoints[_currentPatrolIndex].position);

        if (_agent.remainingDistance < 0.5f)
        {
            _currentState = State.Patrol;
        }
    }
}
