
namespace Platformer
{
    public abstract class AIBehaviour
    {
        protected AIBrain aiBrain;
        protected UpdateMethod updateMethod = UpdateMethod.Update;
    
        public AIBehaviour(AIBrain aiBrain)
        {
            this.aiBrain = aiBrain;
        }
    
        public virtual void Performance(float deltaTime)
        {
        
        }

        public UpdateMethod GetUpdateMode()
        {
            return updateMethod;
        }
    }
}
