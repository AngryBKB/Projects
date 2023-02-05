using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(AIBrain))]
    public class AIController : Controller
    {
        private AIBrain aiBrain;
    
        private void Awake()
        {
            aiBrain = GetComponent<AIBrain>();
        }
    
        public void MoveTo(Vector3 destination)
        {
            var behaviour = new AIMoveToBehaviour(aiBrain);
            behaviour.SetDestination(destination);
            aiBrain.ChangeBehaviour(behaviour);
        }
    
        public void MoveTo(Transform target)
        {
            var behaviour = new AIMoveToBehaviour(aiBrain);
            behaviour.SetTarget(target);
            aiBrain.ChangeBehaviour(behaviour);
        }
    }
}
