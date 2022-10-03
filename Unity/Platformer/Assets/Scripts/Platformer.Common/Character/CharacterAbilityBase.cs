using UnityEngine;

namespace Platformer.Common
{
    [RequireComponent(typeof(CharacterBase))]
    public abstract class CharacterAbilityBase : MonoBehaviour
    {
        protected CharacterBase character;

        protected float deltaTime => Time.deltaTime;

        protected virtual void Awake()
        {
            character = GetComponent<CharacterBase>();
        }

        protected virtual void Start()
        {
            
        }

        protected virtual void OnEnable()
        {
            character.RegisterAbility(this);
        }

        protected virtual void OnDisable()
        {
            character.UnregisterAbility(this);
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