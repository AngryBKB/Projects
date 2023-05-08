// using UnityEngine;
// using UnityEngine.AI;
//
// namespace Platformer
// {
//     [CreateAssetMenu(menuName = "AI/Task/Move", fileName = nameof(BTTaskMove))]
//     public class BTTaskMove : BTTaskNode
//     {
//         [SerializeField]
//         private Vector3 destination;
//         [SerializeField]
//         private Transform target;
//         
//         private NavMeshPath navMeshPath;
//         private Pawn pawn;
//
//         public override void Enter(AIBrain aiBrain, BTMemory memory)
//         {
//             base.Enter(aiBrain, memory);
//             navMeshPath = new NavMeshPath();
//             pawn = aiBrain.GetPawn();
//         }
//
//         public override void TickTask(AIBrain aiBrain, BTMemory memory, float deltaTime)
//         {
//             base.TickTask(aiBrain, memory, deltaTime);
//             
//             var movement = pawn.GetMovement();
//             var nowPosition = movement.GetPosition();
//             var targetPosition = GetTargetPosition();
//             
//             if (NavMesh.CalculatePath(nowPosition, targetPosition, NavMesh.AllAreas, navMeshPath) && navMeshPath.corners.Length > 1)
//             {
//                 var velocity = (navMeshPath.corners[1] - nowPosition) / deltaTime;
//                 movement.RequestMove(velocity);
//             }
//             else
//             {
//                 FinishTask(aiBrain, BTNodeResult.Succeeded);
//             }
//         }
//         
//
//         public void SetGoal(Vector3 goal)
//         {
//             destination = goal;
//             target = null;
//         }
//     
//         public void SetGoal(Transform goal)
//         {
//             target = goal;
//         }
//     
//         public Vector3 GetTargetPosition()
//         {
//             if (target != null)
//             {
//                 return target.position;
//             }
//
//             return destination;
//         }
//         
//         public override string ToString()
//         {
//             return nameof(BTTaskMove);
//         }
//     }
// }
