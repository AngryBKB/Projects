using UnityEngine;
using System;
using System.Collections.Generic;

public class PathMovement : PhysicsMover
{
    [SerializeField]
    private PathMovementLoopType loopType = PathMovementLoopType.Once;

    [SerializeField]
    private Direction2 moveDirection = Direction2.Right;

    [SerializeField]
    private float moveSpeed;

    [SerializeField]
    private Vector3 moveRotation;

    [SerializeField]
    private int startPoint;

    [SerializeField]
    private float minDistanceToGoal = 0.1f;

    [SerializeField]
    private List<PathMovementElement> elements = new List<PathMovementElement>();
    
    private PathMovementState state;
    private float waitingTime;
    private float movingTime;
    private float targetDistance;
    private Direction2 currentMoveDirection = Direction2.Right;
    private Vector3 originPosition;
    private int current;
    private int target;
    private Vector3 deltaPosition;
    private Vector3 deltaRotation;

    protected override void Start()
    {
        base.Start();
        currentMoveDirection = moveDirection;
        originPosition = transform.position;
        target = Mathf.Clamp(startPoint, 0, elements.Count - 1);
        
        UpdateElementsWorldPosition();

        if (elements.Count > 1)
        {
            transform.position = elements[target].worldPosition;
            HandleAtDestination();
        }
        else
        {
            current = target;
            state = PathMovementState.Stop;
        }
    }

    private void UpdateElementsWorldPosition()
    {
        foreach (var element in elements)
        {
            element.worldPosition = originPosition + element.position;
        }
    }

    public override void Simulate(float deltaTime)
    {
        deltaPosition = Vector3.zero;
        deltaRotation = Vector3.zero;
        InternalMove(deltaTime);
        InternalRotate(deltaTime);
        UpdateVelocity(deltaPosition, deltaRotation, deltaTime);
    }

    protected virtual void InternalMove(float deltaTime)
    {
        if (state == PathMovementState.Stop)
        {
            return;
        }

        var currentElement = elements[current];
        if (waitingTime < currentElement.delay)
        {
            waitingTime += deltaTime;
            return;
        }

        var targetElement = elements[target];
        if (loopType == PathMovementLoopType.Restart)
        {
            if (currentMoveDirection == Direction2.Left && current == 0
                || currentMoveDirection == Direction2.Right && current == elements.Count - 1)
            {
                cachedRigidbody.MovePosition(targetElement.worldPosition);
                HandleAtDestination();
                return;
            }
        }

        movingTime += deltaTime;
        state = PathMovementState.Moving;
        var currentPosition = cachedRigidbody.position;
        if (targetDistance > minDistanceToGoal)
        {
            var targetPosition = LerpMove(currentPosition, currentElement, targetElement, currentElement.lerpType, deltaTime);
            deltaPosition = targetPosition - currentPosition;
            cachedRigidbody.MovePosition(targetPosition);
            targetDistance -= deltaPosition.magnitude;
        }
        else
        {
            deltaPosition = targetElement.worldPosition - currentPosition;
            cachedRigidbody.MovePosition(targetElement.worldPosition);
            HandleAtDestination();
        }
    }

    protected virtual void InternalRotate(float deltaTime)
    {
        var currentRotation = cachedRigidbody.rotation;
        var rotation = moveRotation;
        if (current >= 0 && current < elements.Count && elements[current].overrideRotation)
        {
            rotation = elements[current].moveRotation;
        }
        if (rotation.sqrMagnitude > 0)
        {
            deltaRotation = rotation * deltaTime;
            cachedRigidbody.MoveRotation(currentRotation * Quaternion.Euler(deltaRotation));
        }
    }
    
    private void HandleAtDestination()
    {
        if (state == PathMovementState.Stop)
        {
            return;
        }

        waitingTime = 0;
        movingTime = 0;
        targetDistance = 0;
        current = target;
        HandleNextTarget();
        if (state != PathMovementState.Stop)
        {
            state = PathMovementState.Waiting;
            var targetElement = elements[target];
            targetDistance = Vector3.Distance(cachedRigidbody.position, targetElement.worldPosition);
        }
    }

    private void HandleNextTarget()
    {
        switch (loopType)
        {
            case PathMovementLoopType.Once:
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
            case PathMovementLoopType.Loop:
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
            case PathMovementLoopType.PingPong:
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
            case PathMovementLoopType.Restart:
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
            case PathMovementLoopType.Random:

                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private Vector3 LerpMove(Vector3 now, PathMovementElement start, PathMovementElement end, PathMovementLerpType lerpType, float deltaTime)
    {
        Vector3 lerpPosition;
        var speed = start.overrideSpeed ? start.moveSpeed : moveSpeed;
        var delta = speed * deltaTime;
        switch (lerpType)
        {
            case PathMovementLerpType.Uniform:
                lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
                break;
            // case PathMovementLerpType.EaseInOut:
            //     correctPercent = 1;
            //     var distance = Vector3.Distance(start.worldPosition, end.worldPosition);
            //     var easeDistance = start.easeInOutPercent * distance;
            //     var time = easeDistance / (start.overrideSpeed ? start.moveSpeed : moveSpeed);
            //     var d = -0.5f * time * (Mathf.Sin(Mathf.PI) - time);
            //     if (targetDistance < easeDistance)
            //     {
            //         correctPercent = MathLibrary.EaseInOut(movingTime, time);
            //         maxDelta *= correctPercent;
            //     }
            //     else if (distance - targetDistance < easeDistance)
            //     {
            //         correctPercent = MathLibrary.EaseInOut(movingTime, time);
            //         maxDelta *= correctPercent;
            //     }
            //     
            //     lerpPosition = Vector3.MoveTowards(now, end.worldPosition, maxDelta);
            //     break;
            // case PathMovementLerpType.SpeedCurve:
            //     var distance = Vector3.Distance(start.worldPosition, end.worldPosition);
            //     var percent = (distance - targetDistance) / distance;
            //     var newSpeed = start.curve.Evaluate(percent);
            //     correctPercent = newSpeed / speed;
            //     delta = newSpeed * deltaTime;
            //     lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
            //     break;
            // case PathMovementLerpType.PositionCurve:
            //     correctPercent = 1;
            //     var position = start.curve.Evaluate(movingTime);
            //     lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
            //     break;
            default:
                throw new ArgumentOutOfRangeException(nameof(lerpType), lerpType, null);
        }
        
        return lerpPosition;
    }
    
    // private static Vector3 LerpRotate(Quaternion currentRotation, Quaternion targetRotation, PathMovementLerpType lerpType, float maxDelta)
    // {
    //     var lerpPosition = Vector3.zero;
    //     switch (lerpType)
    //     {
    //         case PathMovementLerpType.Uniform:
    //             //lerpPosition = Vector3.MoveTowards(currentPosition, targetPosition, maxDelta);
    //             break;
    //         case PathMovementLerpType.EaseInOut:
    //             break;
    //         default:
    //             throw new ArgumentOutOfRangeException(nameof(lerpType), lerpType, null);
    //     }
    //     
    //     return lerpPosition;
    // }

    public PathMovementState GetState()
    {
        return state;
    }

    public float GetWaitingTime()
    {
        return waitingTime;
    }

    public float GetMovingTime()
    {
        return movingTime;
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
    private void OnValidate()
    {
        originPosition = transform.position;
    }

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

        if (loopType == PathMovementLoopType.Loop && elements.Count > 2)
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