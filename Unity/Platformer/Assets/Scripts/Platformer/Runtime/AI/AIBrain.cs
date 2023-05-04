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
            if (currentBehaviour != null && currentBehaviour.GetUpdateMethod() == UpdateMethod.Update)
            {
                currentBehaviour.Perform(Time.deltaTime);
            }
        }
    
        private void FixedUpdate()
        {
            if (currentBehaviour != null && currentBehaviour.GetUpdateMethod() == UpdateMethod.FixedUpdate)
            {
                currentBehaviour.Perform(Time.deltaTime);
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
