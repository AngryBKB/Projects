using UnityEngine;

namespace Platformer.Example
{
    public class Climbable : Interactable
    {
        [SerializeField, Min(0)]
        private float lenght = 1;

        [SerializeField]
        private Vector3 offset;

        [SerializeField]
        private Vector3 rotationOffset;
        
        [SerializeField]
        private Transform top;

        [SerializeField]
        private Transform bottom;

        [SerializeField, Min(0)]
        private float maxSpeed = 5;

        protected Transform cachedTransform;
        protected Rigidbody cachedRigidbody;

        public override Rigidbody platform
        {
            get
            {
                return cachedRigidbody;
            }
        }

        protected override void Start()
        {
            base.Start();
            cachedTransform = transform;
            cachedRigidbody = GetComponent<Rigidbody>();
        }

        public override void OnAction(IInteractor interactor, ref InputContext context)
        {
            base.OnAction(interactor, ref context);
            var isInteractWith = interactor.IsInteractWith(this);
            if (isInteractWith)
            {
                interactor.CancelInteract(this);
            }
            else
            {
                interactor.OnInteract(this);
            }

            context.Use();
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

        public Vector3 GetRotationOffset()
        {
            return rotationOffset;
        }

        public float GetMaxSpeed()
        {
            return maxSpeed;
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