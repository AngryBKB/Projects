using UnityEngine;
using System;
using System.Collections.Generic;

public class PathMovement : PhysicsSimulator
{
    [SerializeField] private PathMovementType moveType = PathMovementType.Once;
    [SerializeField] private Direction2 moveDirection = Direction2.Right;
    [SerializeField] private float movementSpeed = 2;
    [SerializeField] private int start;
    [SerializeField] private float minDistanceToGoal = 0.1f;
    [SerializeField] private List<PathMovementElement> elements = new List<PathMovementElement>();
    
    private Rigidbody cacheRigidbody;
    private PathMovementState state;
    private float waitingTime;
    private float targetDistance;
    private Direction2 currentMoveDirection = Direction2.Right;
    private Vector3 originPosition;
    private int current;
    private int target;

    public override int priority
    {
        get
        {
            return 100;
        }
    }

    protected virtual void Awake()
    {
        cacheRigidbody = GetComponent<Rigidbody>();
        if (elements.Count > 1)
        {
            originPosition = transform.position;
            target = start >= 0 && start < elements.Count ? start : 0;
            transform.position = originPosition + elements[target].position;
            currentMoveDirection = moveDirection;
            HandleAtDestination();
        }
        else
        {
            state = PathMovementState.Stop;
        }
    }

    public override void Simulate(float deltaTime)
    {
        Move(deltaTime);
    }

    protected virtual void Move(float deltaTime)
    {
        if (state == PathMovementState.Stop)
        {
            return;
        }

        MoveToDestination(deltaTime);
        if (targetDistance <= minDistanceToGoal)
        {
            HandleAtDestination();
        }
    }

    private void MoveToDestination(float deltaTime)
    {
        var currentElement = elements[current];
        if (waitingTime < currentElement.delay)
        {
            waitingTime += deltaTime;
            return;
        }

        if (moveType == PathMovementType.Restart)
        {
            if (currentMoveDirection == Direction2.Left && current == 0
                || currentMoveDirection == Direction2.Right && current == elements.Count - 1)
            {
                targetDistance = 0;
                cacheRigidbody.MovePosition(originPosition + elements[target].position);
                return;
            }
        }

        state = PathMovementState.Moving;
        var currentPosition = cacheRigidbody.position;
        var targetElement = elements[target];
        targetDistance = Vector3.Distance(currentPosition, originPosition + targetElement.position);
        if (targetDistance > minDistanceToGoal)
        {
            var moveDistance = Mathf.Min(deltaTime * movementSpeed, targetDistance);
            var movePosition = moveDistance * (targetElement.position - currentElement.position).normalized;
            cacheRigidbody.MovePosition(currentPosition + movePosition);
            targetDistance -= moveDistance;
        }
    }

    private void HandleAtDestination()
    {
        if (state == PathMovementState.Stop)
        {
            return;
        }

        waitingTime = 0;
        current = target;
        HandleNextTarget();
        if (state != PathMovementState.Stop)
        {
            state = PathMovementState.Waiting;
            targetDistance = Vector3.Distance(cacheRigidbody.position, originPosition + elements[target].position);
        }
    }

    private void HandleNextTarget()
    {
        switch (moveType)
        {
            case PathMovementType.Once:
                if (currentMoveDirection == Direction2.Left)
                {
                    target = current - 1;
                    if (target < 0)
                    {
                        state = PathMovementState.Stop;
                    }
                }
                else
                {
                    target = current + 1;
                    if (target >= elements.Count)
                    {
                        state = PathMovementState.Stop;
                    }
                }

                break;
            case PathMovementType.Loop:
                if (currentMoveDirection == Direction2.Left)
                {
                    target = current - 1;
                    if (target < 0)
                    {
                        target = elements.Count - 1;
                    }
                }
                else
                {
                    target = current + 1;
                    if (target >= elements.Count)
                    {
                        target = 0;
                    }
                }

                break;
            case PathMovementType.PingPong:
                if (currentMoveDirection == Direction2.Left)
                {
                    target = current - 1;
                    if (target < 0)
                    {
                        target = current + 1;
                        currentMoveDirection = Direction2.Right;
                    }
                }
                else
                {
                    target = current + 1;
                    if (target >= elements.Count)
                    {
                        target = current - 1;
                        currentMoveDirection = Direction2.Left;
                    }
                }

                break;
            case PathMovementType.Restart:
                if (currentMoveDirection == Direction2.Left)
                {
                    target = current - 1;
                    if (target < 0)
                    {
                        target = elements.Count - 1;
                    }
                }
                else
                {
                    target = current + 1;
                    if (target >= elements.Count)
                    {
                        target = 0;
                    }
                }

                break;
            case PathMovementType.Random:

                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public PathMovementState GetState()
    {
        return state;
    }

    public float GetWaitingTime()
    {
        return waitingTime;
    }

    public float GetTargetDistance()
    {
        return targetDistance;
    }

    public Direction2 GetCurrentMoveDirection()
    {
        return currentMoveDirection;
    }

    public Vector3 GetOriginPosition()
    {
        return originPosition;
    }

    public List<PathMovementElement> GetElements()
    {
        return elements;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (elements == null || elements.Count == 0)
        {
            return;
        }

        var color = Color.yellow;
        if (!Application.isPlaying)
        {
            originPosition = transform.position;
        }

        for (var i = 0; i < elements.Count - 1; i++)
        {
            var startPosition = originPosition + elements[i].position;
            //var end = offset + elements[(i + 1) % elements.Count].position;
            var endPosition = originPosition + elements[i + 1].position;
            Debug.DrawLine(startPosition, endPosition, color);
        }

        if (moveType == PathMovementType.Loop && elements.Count > 2)
        {
            Debug.DrawLine(originPosition + elements[elements.Count - 1].position, originPosition + elements[0].position, color);
        }

        if (Application.isPlaying && state != PathMovementState.Stop)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(originPosition + elements[current].position, 0.5f);

            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(originPosition + elements[target].position, 0.5f);
        }
    }
#endif
}