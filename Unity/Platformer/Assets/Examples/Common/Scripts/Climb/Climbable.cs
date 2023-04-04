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
        private Vector3 rotationOffset;
        
        [SerializeField]
        private Transform top;

        [SerializeField]
        private Transform bottom;

        protected Transform cachedTransform;
        protected Rigidbody cachedRigidbody;

        protected override void Start()
        {
            base.Start();
            cachedTransform = transform;
            cachedRigidbody = GetComponent<Rigidbody>();
        }

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var climber = (IClimber)interactor;
            if (climber.IsClimbing())
            {
                climber.EndClimb();
            }
            else
            {
                climber.StartClimb(this);
            }
        }
        
        public override bool CanInteract(IInteractor interactor)
        {
            var character = interactor as Character;
            if (character == null)
            {
                return false;
            }

            var climber = interactor as IClimber;
            if (climber == null)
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
            return cachedTransform.position + cachedTransform.rotation * offset;
        }

        public Vector3 GetEndPoint()
        {
            return GetStartPoint() + cachedTransform.up * lenght;
        }

        public void GetPoints(out Vector3 startPoint, out Vector3 endPoint)
        {
            startPoint = GetStartPoint();
            endPoint = startPoint + cachedTransform.up * lenght;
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
            return cachedTransform.up;
        }

        public Quaternion GetRotation()
        {
            return cachedTransform.rotation * Quaternion.Euler(rotationOffset);
        }

        public Rigidbody GetRigidbody()
        {
            return cachedRigidbody;
        }

        public Vector3 GetRotationOffset()
        {
            return rotationOffset;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            cachedTransform = transform;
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