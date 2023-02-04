using UnityEngine;
using System;
using System.Collections.Generic;

namespace Platformer
{
    public class PathMovement : KinematicSimulator
    {
        [SerializeField] private PathMovementLoopType loopType = PathMovementLoopType.Loop;

        [SerializeField] private Direction2 moveDirection = Direction2.Right;

        [SerializeField] private int startPoint;

        [SerializeField] private float minDistanceToGoal = 0.01f;

        [SerializeField] private List<PathMovementElement> elements = new List<PathMovementElement>();

        private PathMovementState state;
        private float waitingTime;
        private float movingTime;
        private float targetDistance;
        private Direction2 currentMoveDirection;
        private Vector3 originPosition;
        private int current;
        private int target;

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
            InternalMove(deltaTime);
            InternalRotate(deltaTime);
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
                var targetPosition = LerpMove(currentPosition, currentElement, targetElement, deltaTime);
                cachedRigidbody.MovePosition(targetPosition);
                var deltaPosition = targetPosition - currentPosition;
                targetDistance -= deltaPosition.magnitude;
            }
            else
            {
                cachedRigidbody.MovePosition(targetElement.worldPosition);
                HandleAtDestination();
            }
        }

        protected virtual void InternalRotate(float deltaTime)
        {
            if (current >= 0 && current < elements.Count)
            {
                var deltaRotation = elements[current].moveRotation * deltaTime;
                cachedRigidbody.MoveRotation(Quaternion.Euler(deltaRotation) * cachedRigidbody.rotation);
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
                    throw new ArgumentOutOfRangeException(nameof(loopType), loopType, null);
            }
        }

        private Vector3 LerpMove(Vector3 now, PathMovementElement start, PathMovementElement end, float deltaTime)
        {
            Vector3 lerpPosition;
            var speed = start.moveSpeed;
            var delta = speed * deltaTime;
            switch (start.lerpType)
            {
                case PathMovementLerpType.Uniform:
                    lerpPosition = Vector3.MoveTowards(now, end.worldPosition, delta);
                    break;
                case PathMovementLerpType.EaseInOut:
                    var distance = Vector3.Distance(start.position, end.position);
                    var percent = Platformer.Math.EaseInOut(movingTime, distance / speed);
                    lerpPosition = Vector3.LerpUnclamped(start.worldPosition, end.worldPosition, percent);
                    break;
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
                    throw new ArgumentOutOfRangeException(nameof(start.lerpType), start.lerpType, null);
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

        public void SetPosition(Vector3 position)
        {
            transform.position = position;
            originPosition = position;
            UpdateElementsWorldPosition();
        }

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
            startPoint = Mathf.Clamp(startPoint, 0, elements.Count - 1);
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
}
