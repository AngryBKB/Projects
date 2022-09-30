using System;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Common
{
    public class PathMovement : MonoBehaviour
    {
        public PathMovementType moveType = PathMovementType.Once;
        public Direction2 moveDirection = Direction2.Right;
        public float movementSpeed = 2;
        public int start;
        public float minDistanceToGoal = 0.1f;
        public List<PathElement> elements = new List<PathElement>();
        [ReadOnly] [SerializeField] private PathMovementState state;
        [ReadOnly] [SerializeField] private Vector3 speed;
        [ReadOnly] [SerializeField] private float waitingTime;
        [ReadOnly] [SerializeField] private float targetDistance;
        [ReadOnly] [SerializeField] private Direction2 currentMoveDirection = Direction2.Right;

        private Transform transformCache;
        private int current;
        private int target;
        public Vector3 Speed => speed;
        private Vector3 originPosition;
        
        public Vector3 OriginPosition => originPosition;

        protected virtual void Awake()
        {
            transformCache = transform;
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

        private void Update()
        {
            if (Time.timeScale != 0)
            {
                Move();
            }
        }

        protected virtual void Move()
        {
            speed.x = 0;
            speed.y = 0;
            speed.z = 0;
            if (state == PathMovementState.Stop)
            {
                return;
            }

            MoveToDestination();
            if (targetDistance <= minDistanceToGoal)
            {
                HandleAtDestination();
            }
        }

        private void MoveToDestination()
        {
            var currentElement = elements[current];
            if (waitingTime < currentElement.delay)
            {
                waitingTime += Time.deltaTime;
                return;
            }

            if (moveType == PathMovementType.Restart)
            {
                if (currentMoveDirection == Direction2.Left && current == 0 
                    || currentMoveDirection == Direction2.Right && current == elements.Count - 1)
                {
                    targetDistance = 0;
                    transformCache.position = originPosition + elements[target].position;
                    return;
                }
            }

            state = PathMovementState.Moving;
            var currentPosition = transformCache.position;
            var targetElement = elements[target];
            targetDistance = Vector3.Distance(currentPosition, originPosition + targetElement.position);
            if (targetDistance > minDistanceToGoal)
            {
                var moveDistance = Mathf.Min(Time.deltaTime * movementSpeed, targetDistance);
                var movePosition = moveDistance * (targetElement.position - currentElement.position).normalized;
                transformCache.position = currentPosition + movePosition;
                speed = movePosition / Time.deltaTime;
                targetDistance -= moveDistance;
                OnMoving(movePosition);
            }
        }

        protected virtual void OnMoving(Vector3 move)
        {
            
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
                targetDistance = Vector3.Distance(transformCache.position, originPosition + elements[target].position);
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
}