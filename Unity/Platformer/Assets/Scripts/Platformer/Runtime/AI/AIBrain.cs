using UnityEngine;

namespace Platformer
{
    public class AIBrain : MonoBehaviour
    {
        private AIController aiController;
        private AIBehaviour currentBehaviour;
    
        private void Awake()
        {
            aiController = GetComponent<AIController>();
        }
    
        private void Update()
        {
            if (currentBehaviour != null && currentBehaviour.GetUpdateMode() == UpdateMethod.Update)
            {
                currentBehaviour.Performance(Time.deltaTime);
            }
        }
    
        private void FixedUpdate()
        {
            if (currentBehaviour != null && currentBehaviour.GetUpdateMode() == UpdateMethod.FixedUpdate)
            {
                currentBehaviour.Performance(Time.deltaTime);
            }
        }
    
        public void ChangeBehaviour(AIBehaviour behaviour)
        {
            currentBehaviour = behaviour;
        }
    
        public Pawn GetPawn()
        {
            return aiController.GetPawn();
        }
    }
}
