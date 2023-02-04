using UnityEngine;
using UnityEngine.AI;

namespace Platformer
{
    public class AIMoveToBehaviour : AIBehaviour
    {
        [SerializeField]
        private float stoppingDistance = 1f;
        
        private Vector3 destination;
        private Transform target;
        private readonly NavMeshPath navMeshPath;
        private readonly Pawn pawn;
        private bool isReached;
    
        public AIMoveToBehaviour(AIBrain aiBrain) : base(aiBrain)
        {
            updateMode = UpdateMode.FixedUpdate;
            navMeshPath = new NavMeshPath();
            pawn = aiBrain.GetPawn();
        }
        
        public override void Performance(float deltaTime)
        {
            base.Performance(deltaTime);
            if (isReached)
            {
                return;
            }
            
            var movement = pawn.GetMovement();
            if (movement == null)
            {
                return;
            }
    
            var direction = Vector3.zero;
            var nowPosition = movement.GetPosition();
            var targetPosition = GetTargetPosition();
            if (Vector3.Distance(targetPosition, nowPosition) > stoppingDistance)
            {
                if (NavMesh.CalculatePath(nowPosition, targetPosition, NavMesh.AllAreas, navMeshPath) && navMeshPath.corners.Length > 1)
                {
                    ModifyNavPath();
                    var targetCorner = navMeshPath.corners[1];
                    var distance = Vector3.Distance(targetCorner, nowPosition);
                    var displacement = movement.GetVelocity() * deltaTime;
                    if (displacement.sqrMagnitude > distance * distance)
                    {
                        if (navMeshPath.corners.Length > 2)
                        {
                            movement.RedirectionVelocity(Vector3.Normalize(navMeshPath.corners[2] - targetCorner));
                        }
                        else
                        {
                            movement.SetVelocity(Vector3.zero);
                        }
    
                        movement.SetPosition(targetCorner);
                    }
                    else
                    {
                        direction = Vector3.Normalize(navMeshPath.corners[1] - navMeshPath.corners[0]);
                    }
                }
            }
    
            pawn.SetMovementInput(direction);
        }
    
        private void ModifyNavPath()
        {
            var max = Mathf.Min(navMeshPath.corners.Length, 3);
            var offset = -pawn.transform.up * (0.0833333f - 0/*CharacterMovement.SkinWidth*/);
            for (var i = 0; i < max; i++)
            {
                navMeshPath.corners[i] += offset;
            }
        }
        
        public void SetDestination(Vector3 newDestination)
        {
            destination = newDestination;
            target = null;
            isReached = false;
        }
    
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            destination = Vector3.zero;
            isReached = false;
        }
    
        public Vector3 GetTargetPosition()
        {
            if (destination.sqrMagnitude > 0)
            {
                return destination;
            }
    
            return target.position;
        }
    }
}
