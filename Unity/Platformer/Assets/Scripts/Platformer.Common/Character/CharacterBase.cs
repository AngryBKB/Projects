using System.Collections.Generic;
using UnityEngine;
using Platformer.Gameplay;

namespace Platformer.Common
{
    [DisallowMultipleComponent]
    public abstract class CharacterBase : Pawn
    {
        [ReadOnly][SerializeField] protected List<CharacterAbilityBase> abilities = new List<CharacterAbilityBase>();
        protected Transform model;

        protected Vector3 originModelScale;

        protected virtual void Awake()
        {
            model = transform.Find("Model");
            originModelScale = model.localScale;
        }

        protected virtual void Start()
        {
            
        }

        public virtual bool RegisterAbility(CharacterAbilityBase ability)
        {
            if (!abilities.Contains(ability))
            {
                abilities.Add(ability);
                return true;
            }

            return false;
        }

        public virtual bool UnregisterAbility(CharacterAbilityBase ability)
        {
            return abilities.Remove(ability);
        }

        public T FindAbility<T>() where T : CharacterAbilityBase
        {
            foreach (var ability in abilities)
            {
                if (ability is T t)
                {
                    return t;
                }
            }

            return null;
        }
    }
}