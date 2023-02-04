
namespace Platformer
{
    public abstract class AIBehaviour
    {
        protected AIBrain aiBrain;
        protected UpdateMode updateMode = UpdateMode.Update;
    
        public AIBehaviour(AIBrain aiBrain)
        {
            this.aiBrain = aiBrain;
        }
    
        public virtual void Performance(float deltaTime)
        {
        
        }

        public UpdateMode GetUpdateMode()
        {
            return updateMode;
        }
    }
}
