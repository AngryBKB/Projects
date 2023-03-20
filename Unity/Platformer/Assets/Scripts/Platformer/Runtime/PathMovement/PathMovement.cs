using UnityEngine;
using System.Collections.Generic;

namespace Platformer
{
    public class PathMovement : KinematicSimulator, ICharacterAttacher
    {
        [SerializeField]
        private LoopMethod loopMethod = LoopMethod.Loop;

        [SerializeField]
        private PathMovementRunningMethod runningMethod = PathMovementRunningMethod.Default;

        [SerializeField]
        private Direction2 moveDirection = Direction2.Right;

        [SerializeField, Min(0)]
        private int startPoint;

        [SerializeField]
        private List<PathMovementElement> elements = new List<PathMovementElement>();

        private PathMovementState state;
        private float time;
        private Direction2 currentMoveDirection;
        private Vector3 originPosition;
        private int current;
        private int target;

        public int attachedNum
        {
            get;
            private set;
        }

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
            if (runningMethod == PathMovementRunningMethod.CharacterAttached && attachedNum == 0)
            {
                return;
            }
            
            InternalMove(deltaTime);
            InternalRotate(deltaTime);
        }

        protected virtual void InternalMove(float deltaTime)
        {
            if (state == PathMovementState.Stop)
            {
                return;
            }

            time += deltaTime;
            var currentElement = elements[current];
            if (state == PathMovementState.Waiting)
            {
                if (time <= currentElement.delay)
                {
                    return;
                }

                time = 0;
                state = PathMovementState.Moving;
            }

            var targetElement = elements[target];
            if (loopMethod == LoopMethod.Restart)
            {
                if (currentMoveDirection == Direction2.Left && current == 0
                    || currentMoveDirection == Direction2.Right && current == elements.Count - 1)
                {
                    cachedRigidbody.MovePosition(targetElement.worldPosition);
                    HandleAtDestination();
                    return;
                }
            }

            if (time < currentElement.definition.GetDuration())
            {
                var weight = currentElement.definition.GetWeight(time);
                var position = Vector3.LerpUnclamped(currentElement.worldPosition, targetElement.worldPosition, weight);
                var rotation = Vector3.LerpUnclamped(Vector3.zero, currentElement.rotation, weight);
                cachedRigidbody.MovePosition(position);
                cachedRigidbody.MoveRotation(Quaternion.Euler(rotation) * currentElement.worldRotation);
            }
            else
            {
                cachedRigidbody.MovePosition(targetElement.worldPosition);
                cachedRigidbody.MoveRotation(Quaternion.Euler(currentElement.rotation) * currentElement.worldRotation);
                HandleAtDestination();
            }
        }

        protected virtual void InternalRotate(float deltaTime)
        {
            if (current >= 0 && current < elements.Count && elements.Count == 1)
            {
                var deltaRotation = elements[current].rotation * deltaTime;
                cachedRigidbody.MoveRotation(Quaternion.Euler(deltaRotation) * cachedRigidbody.rotation);
            }
        }

        private void HandleAtDestination()
        {
            if (state == PathMovementState.Stop)
            {
                return;
            }
            
            time = 0;
            current = target;
            elements[current].worldRotation = cachedRigidbody.rotation;
            HandleNextTarget();
            if (state != PathMovementState.Stop)
            {
                state = PathMovementState.Waiting;
            }
        }

        private void HandleNextTarget()
        {
            switch (loopMethod)
            {
                case LoopMethod.Once:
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
                case LoopMethod.Loop:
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
                case LoopMethod.PingPong:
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
                case LoopMethod.Restart:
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
                case LoopMethod.Random:
                    var index = Random.Range(0, elements.Count - 1);
                    if (index < current)
                    {
                        target = index;
                    }
                    else
                    {
                        target = index + 1;
                    }
                    
                    break;
            }
        }

        public void OnCharacterAttach(Character character)
        {
            attachedNum += 1;
        }

        public void OnCharacterDetach(Character character)
        {
            attachedNum -= 1;
        }

        public void SetPosition(Vector3 position)
        {
            originPosition = position;
            transform.position = position;
            cachedRigidbody.position = position;
            UpdateElementsWorldPosition();
        }

        public PathMovementState GetState()
        {
            return state;
        }

        public float GetTime()
        {
            return time;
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

            if (loopMethod == LoopMethod.Loop && elements.Count > 2)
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
