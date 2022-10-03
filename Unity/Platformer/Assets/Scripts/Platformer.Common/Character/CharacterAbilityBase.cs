using UnityEngine;

namespace Platformer.Common
{
    [RequireComponent(typeof(CharacterBase))]
    public abstract class CharacterAbilityBase : MonoBehaviour
    {
        protected CharacterBase characterBase;

        protected float deltaTime => Time.deltaTime;

        protected virtual void Awake()
        {
            characterBase = GetComponent<CharacterBase>();
        }

        protected virtual void Start()
        {
            
        }

        protected virtual void OnEnable()
        {
            characterBase.RegisterAbility(this);
        }

        protected virtual void OnDisable()
        {
            characterBase.UnregisterAbility(this);
        }

        public virtual void EarlyProcessAbilities()
        {
            
        }

        public virtual void ProcessAbilities()
        {
            
        }

        public virtual void LateProcessAbility()
        {
            
        }
    }
}