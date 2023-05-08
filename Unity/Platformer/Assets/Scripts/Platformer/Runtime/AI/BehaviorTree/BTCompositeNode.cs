// using System.Collections.Generic;
// using UnityEngine;
//
// namespace Platformer
// {
//     public abstract class BTCompositeNode : BTNode
//     {
//         [SerializeField]
//         protected BTCompositeChild[] childrens = new BTCompositeChild[0];
//
//         public BTNode GetChild(int index)
//         {
//             if (index >= 0 && index < childrens.Length)
//             {
//                 return childrens[index].node;
//             }
//
//             return null;
//         }
//         
//         public int GetChildNum()
//         {
//             return childrens.Length;
//         }
//
//         public override void GetChilds(List<BTNode> nodes)
//         {
//             base.GetChilds(nodes);
//             foreach (var child in childrens)
//             {
//                 child.node.GetChilds(nodes);
//             }
//         }
//         
//         public override BTMemory GetMemory()
//         {
//             return new BTCompositeMemory();
//         }
//     }
//     
//     public class BTCompositeMemory : BTMemory
//     {
//         public int currentChild;
//     }
// }