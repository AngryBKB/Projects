// using System.Collections.Generic;
// using UnityEngine;
//
// namespace Platformer
// {
//     public abstract class BTNode : ScriptableObject
//     {
//         protected int executionIndex;
//         protected BTCompositeNode parent;
//
//         public virtual void Init(AIBrain brain)
//         {
//             
//         }
//
//         public void SetExecutionIndex(int value)
//         {
//             executionIndex = value;
//         }
//         
//         public int GetExecutionIndex()
//         {
//             return executionIndex;
//         }
//         
//
//         public virtual void Enter(AIBrain aiBrain, BTMemory memory)
//         {
//             
//         }
//         
//         // public virtual void Perform(AIBrain aiBrain, float deltaTime, BTMemory memory)
//         // {
//         //
//         // }
//
//         public virtual void Exit(AIBrain aiBrain, BTMemory memory)
//         {
//             
//         }
//
//         public virtual void GetChilds(List<BTNode> nodes)
//         {
//             nodes.Add(this);
//         }
//
//         public virtual BTMemory GetMemory()
//         {
//             return null;
//         }
//
//         public override string ToString()
//         {
//             return nameof(BTNode);
//         }
//
//         public void SetParent(BTCompositeNode p)
//         {
//             parent = p;
//         }
//
//         public BTCompositeNode GetParent()
//         {
//             return parent;
//         }
//     }
// }
