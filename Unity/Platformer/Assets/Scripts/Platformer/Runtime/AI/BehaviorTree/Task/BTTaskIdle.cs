// using UnityEngine;
//
// namespace Platformer
// {
//     [CreateAssetMenu(menuName = "AI/Task/Idle", fileName = nameof(BTTaskIdle))]
//     public class BTTaskIdle : BTTaskNode
//     {
//         public override void Enter(AIBrain aiBrain, BTMemory memory)
//         {
//             base.Enter(aiBrain, memory);
//             aiBrain.GetPawn().StopMovement();
//         }
//
//         public override void TickTask(AIBrain aiBrain, BTMemory memory, float deltaTime)
//         {
//             base.TickTask(aiBrain, memory, deltaTime);
//             aiBrain.GetPawn().StopMovement();
//         }
//         
//         public override string ToString()
//         {
//             return nameof(BTTaskIdle);
//         }
//     }
// }