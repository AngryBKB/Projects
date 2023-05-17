using BehaviorDesigner.Runtime;
using UnityEngine;

namespace Platformer
{
    public class AIBrain : Behavior
    {
        [SerializeField]
        private BehaviorTreeAsset asset;
        
        private AIController controller;

        private void Awake()
        {
            controller = GetComponent<AIController>();
            StartStree(asset);
        }

        public void StartStree(BehaviorTreeAsset a)
        {
            ExternalBehavior = a;
        }

        public Pawn GetPawn()
        {
            return controller.GetPawn();
        }
    }   
}