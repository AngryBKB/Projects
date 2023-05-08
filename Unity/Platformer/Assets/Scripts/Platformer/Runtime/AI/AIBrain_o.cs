// using UnityEngine;
// using System.Collections.Generic;
//
// namespace Platformer
// {
//     public class AIBrain : MonoBehaviour
//     {
//         [SerializeField]
//         private UpdateMethod updateMethod = UpdateMethod.FixedUpdate;
//         private readonly List<BehaviorTreeInstance> btInstance = new List<BehaviorTreeInstance>();
//
//         private AIController aiController;
//         private int activeInstanceIdx;
//     
//         private void Awake()
//         {
//             aiController = GetComponent<AIController>();
//         }
//
//         private void Update()
//         {
//             if (updateMethod == UpdateMethod.Update)
//             {
//                 OnUpdate(Time.deltaTime);
//             }
//         }
//     
//         private void FixedUpdate()
//         {
//             if (updateMethod == UpdateMethod.FixedUpdate)
//             {
//                 OnUpdate(Time.deltaTime);
//             }
//         }
//
//         private void CustomUpdate(float deltaTime)
//         {
//             if (updateMethod == UpdateMethod.Custom)
//             {
//                 OnUpdate(deltaTime);
//             }
//         }
//         
//         private void OnUpdate(float deltaTime)
//         {
//             if (activeInstanceIdx < 0 || activeInstanceIdx >= btInstance.Count)
//             {
//                 return;
//             }
//         }
//
//         public void RunBehaviorTree(BehaviorTree behaviorTree)
//         {
//             if (behaviorTree == null)
//             {
//                 return;
//             }
//             
//             var instance = new BehaviorTreeInstance
//             {
//                 behaviorTree = behaviorTree,
//                 aiBrain = this,
//             };
//
//             var index = 0;
//             var rootNode = behaviorTree.rootNode;
//
//             InitBTNode(rootNode, ref index, instance);
//             InitChildsNode(rootNode, ref index, instance);
//
//             instance.activeNode = behaviorTree.rootNode;
//             btInstance.Add(instance);
//             activeInstanceIdx = btInstance.Count - 1;
//         }
//
//         private void InitChildsNode(BTCompositeNode rootNode, ref int index, BehaviorTreeInstance instance)
//         {
//             for (var i = 0; i < rootNode.GetChildNum(); i++)
//             {
//                 var node = rootNode.GetChild(i);
//                 InitBTNode(node, ref index, instance);
//                 node.SetParent(rootNode);
//                 if (node is BTCompositeNode compositeNode)
//                 {
//                     InitChildsNode(compositeNode, ref index, instance);
//                 }
//             }         
//         }
//
//         private void InitBTNode(BTNode node, ref int index, BehaviorTreeInstance instance)
//         {
//             node.Init(this);
//             node.SetExecutionIndex(index);
//             instance.memories.Add(index, node.GetMemory());
//             index += 1;
//         }
//
//         public void OnTaskFinished(BTTaskNode task, BTNodeResult result)
//         {
//             var instance = GetActiveBehaviorTreeInstance();
//             if (instance != null)
//             {
//                 
//             }
//         }
//
//         public BehaviorTreeInstance GetActiveBehaviorTreeInstance()
//         {
//             if (activeInstanceIdx >= 0 && activeInstanceIdx < btInstance.Count)
//             {
//                 return btInstance[activeInstanceIdx];
//             }
//
//             return null;    
//         }
//         
//         public BehaviorTree GetCurrentBehaviorTree()
//         {
//             if (activeInstanceIdx >= 0 && activeInstanceIdx < btInstance.Count)
//             {
//                 return btInstance[activeInstanceIdx].behaviorTree;
//             }
//
//             return null;
//         }
//
//         public Pawn GetPawn()
//         {
//             return aiController.GetPawn();
//         }
//     }
// }
