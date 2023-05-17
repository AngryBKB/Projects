// namespace Platformer
// {
//     public abstract class BTTaskNode : BTNode
//     {
//         public virtual BTNodeResult ExecuteTask(AIBrain aiBrain, BTMemory memory)
//         {
//             return BTNodeResult.Succeeded;
//         }
//
//         public virtual void TickTask(AIBrain aiBrain, BTMemory memory, float deltaTime)
//         {
//             
//         }
//     
//         public void FinishTask(AIBrain aiBrain, BTNodeResult result)
//         {
//             aiBrain.OnTaskFinished(this, result);
//         }
//     }
// }