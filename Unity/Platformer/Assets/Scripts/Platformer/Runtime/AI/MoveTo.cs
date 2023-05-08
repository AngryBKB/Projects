using System;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;
using UnityEngine.AI;
using Action = BehaviorDesigner.Runtime.Tasks.Action;

namespace Platformer
{
    [Serializable]
    public class MoveTo : Action
    {
        [SerializeField]
        private Vector3 position;
        [SerializeField]
        private Transform target;
        
        private NavMeshPath navMeshPath;

        public override void OnStart()
        {
            base.OnStart();
            navMeshPath = new NavMeshPath();
        }

        public override TaskStatus OnUpdate()
        {
            var tree = Owner as BehaviorTree;
            if (tree == null)
            {
                return TaskStatus.Failure;
            }

            var pawn = tree.GetAIBrain().GetPawn();
            var movement = pawn.GetMovement();
            var nowPosition = movement.GetPosition();
            var targetPosition = GetTargetPosition();

            if (NavMesh.CalculatePath(nowPosition, targetPosition, NavMesh.AllAreas, navMeshPath) && navMeshPath.corners.Length > 1)
            {
                var velocity = (navMeshPath.corners[1] - nowPosition) / Time.deltaTime;
                movement.RequestMove(velocity);
                return TaskStatus.Running;
            }

            return TaskStatus.Success;
        }

        public Vector3 GetTargetPosition()
        {
            if (target != null)
            {
                return target.position;
            }

            return position;
        }
    }
}