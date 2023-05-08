using BehaviorDesigner.Runtime;

namespace Platformer
{
    public class BehaviorTree : Behavior
    {
        public AIBrain aiBrain;

        private void Awake()
        {
            aiBrain = GetComponent<AIBrain>();
        }

        public AIBrain GetAIBrain()
        {
            return aiBrain;
        }
    }
}