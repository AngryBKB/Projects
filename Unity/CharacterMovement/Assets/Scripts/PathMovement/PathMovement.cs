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
    
    private Rigidbody cacheRigidbody;
    private PathMovementState state;
    private float waitingTime;
    private float movingTime;
    private float targetDistance;
    private Direction2 currentMoveDirection = Direction2.Right;
    private Vector3 originPosition;
    private int current;
    private int target;
    private float estimateTime;
    private Vector3 deltaPosition;
    private Quaternion deltaRotation;

    protected virtual void Awake()
    {
        cacheRigidbody = GetComponent<Rigidbody>();
        cacheRigidbody.useGravity = false;
        cacheRigidbody.isKinematic = true;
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
        deltaRotation = Quaternion.identity;
        InternalMove(deltaTime);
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

        if (loopType == PathMovementLoopType.Restart)
        {
            if (currentMoveDirection == Direction2.Left && current == 0
                || currentMoveDirection == Direction2.Right && current == elements.Count - 1)
            {
                targetDistance = 0;
                //cacheRigidbody.MovePosition(elements[target].worldPosition);
                cacheRigidbody.position = elements[target].worldPosition;
                HandleAtDestination();
                return;
            }
        }

        movingTime += deltaTime;
        state = PathMovementState.Moving;
        var currentPosition = cacheRigidbody.position;
        var currentRotation = cacheRigidbody.rotation;
        var targetElement = elements[target];
        //targetDistance = Vector3.Distance(currentPosition, targetElement.worldPosition);
        if (targetDistance > minDistanceToGoal)
        {
            var targetPosition = LerpMove(currentPosition, currentElement, targetElement, currentElement.lerpType, deltaTime, out var correctPercent);
            deltaPosition = targetPosition - currentPosition;
            //cacheRigidbody.MovePosition(targetPosition);
            cacheRigidbody.position = targetPosition;
            targetDistance -= deltaPosition.magnitude;

            var rotation = currentElement.overrideRotation ? currentElement.moveRotation : moveRotation;
            deltaRotation = Quaternion.Euler(rotation * (deltaTime * correctPercent));
            //cacheRigidbody.MoveRotation(currentRotation * deltaRotation);
            cacheRigidbody.rotation = currentRotation * deltaRotation;
        }
        else
        {
            deltaPosition = targetElement.worldPosition - currentPosition;
            cacheRigidbody.position = targetElement.worldPosition;
            HandleAtDestination();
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
        current = target;
        HandleNextTarget();
        if (state != PathMovementState.Stop)
        {
            state = PathMovementState.Waiting;
            var targetElments = elements[target];
            targetDistance = Vector3.Distance(cacheRigidbody.position, elements[target].worldPosition);
            estimateTime = targetDistance / (targetElments.overrideSpeed ? targetElments.moveSpeed : moveSpeed);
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

    private Vector3 LerpMove(Vector3 now, PathMovementElement start, PathMovementElement end, PathMovementLerpType lerpType, float deltaTime, out float correctPercent)
    {
        Vector3 lerpPosition;
        var speed = start.overrideSpeed ? start.moveSpeed : moveSpeed;
        var delta = speed * deltaTime;
        switch (lerpType)
        {
            case PathMovementLerpType.Uniform:
                correctPercent = 1;
                lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
                break;
            case PathMovementLerpType.EaseInOut:
                // correctPercent = 1;
                // var distance = Vector3.Distance(start.worldPosition, end.worldPosition);
                // var easeDistance = start.easeInOutPercent * distance;
                // var time = easeDistance / (start.overrideSpeed ? start.moveSpeed : moveSpeed);
                // var d = -0.5f * time * (Mathf.Sin(Mathf.PI) - time);
                // if (targetDistance < easeDistance)
                // {
                //     correctPercent = MathLibrary.EaseInOut(movingTime, time);
                //     maxDelta *= correctPercent;
                // }
                // else if (distance - targetDistance < easeDistance)
                // {
                //     correctPercent = MathLibrary.EaseInOut(movingTime, time);
                //     maxDelta *= correctPercent;
                // }
                //
                // lerpPosition = Vector3.MoveTowards(now, end.worldPosition, maxDelta);
                throw new NotImplementedException(lerpType.ToString());
                //break;
            case PathMovementLerpType.SpeedCurve:
                var distance = Vector3.Distance(start.worldPosition, end.worldPosition);
                var percent = (distance - targetDistance) / distance;
                var newSpeed = start.curve.Evaluate(percent);
                correctPercent = newSpeed / speed;
                delta = speed * deltaTime;
                lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
                break;
            case PathMovementLerpType.PositionCurve:
                correctPercent = 1;
                var position = start.curve.Evaluate(movingTime);
                lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
                break;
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