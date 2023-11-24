using UnityEngine;

namespace Platformer.Example
{
    public class CharacterTransition : MonoBehaviour
    {
        protected CharacterAnimancer animancer;

        public virtual void Init(CharacterAnimancer anim)
        {
            animancer = anim;
        }
        
        public virtual bool CanEnter()
        {
            return true;
        }

        public virtual void Enter()
        {
            
        }

        public virtual void OnUpdate()
        {
            
        }

        public virtual void OnMove()
        {
            
        }

        public virtual bool CanExit()
        {
            return true;
        }

        public virtual void Exit()
        {
            
        }
    }
}