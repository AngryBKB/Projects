using System;
using Framework.Core;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Collider))]
    public abstract class RPGGameplayAbilityAuraActor : Actor
    {
        private GameplayAbility gameplayAbility;
        
        public event Action<Actor> onActorEnter;
        public event Action<Actor> onActorExit;

        public void Initialize(GameplayAbility ability)
        {
            gameplayAbility = ability;
        }

        public void SetParent(Transform parent)
        {
            transform.SetParent(parent);
            transform.Identity();
        }
        
        public void SetPosition(Vector3 position)
        {
            transform.position = position;
        }

        public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (onActorEnter != null && other.TryGetComponent(out Actor actor))
            {
                onActorEnter.Invoke(actor);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (onActorExit != null && other.TryGetComponent(out Actor actor))
            {
                onActorExit.Invoke(actor);
            }
        }
    }
}