using System;
using Framework.Gameplay;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayCue/GameplayCueNotify_Static", fileName = nameof(GameplayCueNotify_Static))]
    public class GameplayCueNotify_Static : ScriptableObject
    {
        /** Does this Cue override other cues, or is it called in addition to them? E.g., If this is Damage.Physical.Slash, we wont call Damage.Physical after we run this cue. */
        [SerializeField]
        public bool isOverride = true;
        
        public virtual bool HandlesEvent(GameplayCueEvent type)
        {
            return true;
        }
        
        public virtual void HandleGameplayCue(Actor target, GameplayCueEvent type, in GameplayCueParameters parameters, GameplayTag matchTag)
        {
            switch (type)
            {
                case GameplayCueEvent.OnActive:
                    OnActive(target, in parameters);
                    break;
                case GameplayCueEvent.WhileActive:
                    WhileActive(target, in parameters);
                    break;
                case GameplayCueEvent.Executed:
                    OnExecuted(target, in parameters);
                    break;
                case GameplayCueEvent.Removed:
                    OnRemoved(target, in parameters);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        protected virtual void OnActive(Actor target, in GameplayCueParameters parameters)
        {
            
        }
        
        protected virtual void WhileActive(Actor target, in GameplayCueParameters parameters)
        {
            
        }
        
        protected virtual void OnExecuted(Actor target, in GameplayCueParameters parameters)
        {
            
        }
        
        protected virtual void OnRemoved(Actor target, in GameplayCueParameters parameters)
        {
            
        }
    }
}