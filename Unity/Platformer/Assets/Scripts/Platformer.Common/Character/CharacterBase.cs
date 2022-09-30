using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Common
{
    public abstract class CharacterBase : MonoBehaviour
    {
        [SerializeField] private PlayerID playerID;
        [ReadOnly][SerializeField] protected List<CharacterAbilityBase> abilities = new List<CharacterAbilityBase>();

        public PlayerID PlayerID => playerID;
        
        public virtual void SetSpawnDirection(Vector2 direction)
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