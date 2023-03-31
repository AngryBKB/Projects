using UnityEngine;

namespace Platformer.Example
{
    public class Climbable : Interactable
    {
        [SerializeField, Min(0)]
        private float lenght;

        [SerializeField]
        private Vector3 offset;
        
        [SerializeField]
        private Transform top;

        [SerializeField]
        private Transform bottom;

        protected Transform cachedTranform;
        protected Rigidbody cachedRigidbody;

        protected override void Start()
        {
            base.Start();
            cachedTranform = transform;
            cachedRigidbody = GetComponent<Rigidbody>();
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            cachedTranform = transform;
        }
#endif

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var character = (Character)interactor;
            var movement = (ThirdPersonCharacterMovement)character.GetCharacterMovement();
            if (movement.IsMovementMode(MovementMode.Custom, (int)CustomMovementMode.Climb))
            {
                movement.ExitClimb();
            }
            else
            {
                var info = new ClimbInfo()
                {
                    climbable = this,
                    state = ClimbState.Grabbing,
                };

                info.endPosition = FindClosestPointOnPath(movement.GetPosition(), out info.overstep);
                info.endRotation = cachedTranform.rotation;
                    
                movement.EnterClimb(info);
                movement.SetPlatform(cachedRigidbody);
            }
        }
        
        public override bool CanInteract(IInteractor interactor)
        {
            var character = interactor as Character;
            if (character == null)
            {
                return false;
            }

            return true;
        }

        public override bool CanInteract(IInteractor interactor, in InputContext context)
        {
            return base.CanInteract(interactor, in context) && context.context.started;
        }

        public Vector3 GetStartPoint()
        {
            return cachedTranform.position + cachedTranform.InverseTransformVector(offset);
        }

        public Vector3 GetEndPoint()
        {
            return GetStartPoint() + cachedTranform.up * lenght;
        }

        public void GetPoints(out Vector3 startPoint, out Vector3 endPoint)
        {
            startPoint = GetStartPoint();
            endPoint = startPoint + cachedTranform.up * lenght;
        }

        public Vector3 FindClosestPointOnPath(Vector3 position, out float overstep)
        {
            GetPoints(out var startPoint, out var endPoint);
            return Math.FindClosestPointOnSegment(position, startPoint, endPoint, out overstep);
        }

        public Transform GetTop()
        {
            return top;
        }

        public Transform GetBottom()
        {
            return bottom;
        }

        public Vector3 GetDirection()
        {
            return cachedTranform.up;
        }

        public Quaternion GetRotation()
        {
            return cachedTranform.rotation;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            GetPoints(out var startPoint, out var endPoint);
            Gizmos.DrawLine(startPoint, endPoint);
            
            if (top != null)
            {
                Gizmos.DrawWireSphere(top.position, 0.2f);
            }

            if (bottom != null)
            {
                Gizmos.DrawWireSphere(bottom.position, 0.2f);
            }
        }
#endif
    }
}