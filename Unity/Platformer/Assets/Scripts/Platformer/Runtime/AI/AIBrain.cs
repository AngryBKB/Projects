using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(BehaviorTree))]
    public class AIBrain : MonoBehaviour
    {
        [SerializeField]
        private BehaviorTreeAsset asset;

        private BehaviorTree behaviorTree;
        private AIController controller;

        private void Awake()
        {
            behaviorTree = GetComponent<BehaviorTree>();
            controller = GetComponent<AIController>();
        }

        private void Start()
        {
            StartStree(asset);
        }

        public void StartStree(BehaviorTreeAsset a)
        {
            behaviorTree.ExternalBehavior = a;
        }

        public Pawn GetPawn()
        {
            return controller.GetPawn();
        }
    }   
}