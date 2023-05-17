// using UnityEngine;
//
// namespace Platformer
// {
//     [CreateAssetMenu(menuName = "AI/Composite/Sequence", fileName = nameof(BTCompositeSequence))]
//     public class BTCompositeSequence : BTCompositeNode
//     {
//         public void Perform(AIBrain aiBrain, float deltaTime, BTMemory memory)
//         {
//             var compositeMemory = (BTCompositeMemory)memory;
//             var node = GetChild(compositeMemory.currentChild);
//         }
//     }
// }