using UnityEngine;

namespace Platformer
{
    [RequireComponent(typeof(AIBrain))]
    public class AIController : Controller
    {
        protected AIBrain aiBrain;
    
        private void Awake()
        {
            aiBrain = GetComponent<AIBrain>();
        }

        protected virtual void Start()
        {
            
        }

        public void MoveTo(Vector3 destination)
        {
            
        }
    
        public void MoveTo(Transform target)
        {
            
        }
    }
}
