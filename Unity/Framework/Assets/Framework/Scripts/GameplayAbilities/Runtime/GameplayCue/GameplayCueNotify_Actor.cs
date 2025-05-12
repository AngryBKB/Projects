using System;
using Framework.Gameplay;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
	[DisallowMultipleComponent]
    public class GameplayCueNotify_Actor : MonoBehaviour
    {
	    public bool isOverride = true;

	    /** We will auto destroy (recycle) this GameplayCueActor when the OnRemove event fires (after OnRemove is called). */
	    public bool autoDestroyOnRemove = true;

	    /** If bAutoDestroyOnRemove is true, the actor will stay alive for this many seconds before being auto destroyed. */
	    [Min(0)]
	    public float autoDestroyDelay;
	    
        /**
	    *	Does this cue get a new instance for each instigator? For example if two instigators apply a GC to the same source, do we create two of these GameplayCue Notify actors or just one?
	    *	If the notify is simply playing FX or sounds on the source, it should not need unique instances. If this Notify is attaching a beam from the instigator to the target, it does need a unique instance per instigator.
	    */ 
        public bool uniqueInstancePerInstigator;

        /**
	    *	Does this cue get a new instance for each source object? For example if two source objects apply a GC to the same source, do we create two of these GameplayCue Notify actors or just one?
	    *	If the notify is simply playing FX or sounds on the source, it should not need unique instances. If this Notify is attaching a beam from the source object to the target, it does need a unique instance per instigator.
	    */ 	 
        public bool uniqueInstancePerSourceObject;
        
        /**
	    *	Does this cue trigger its OnActive event if it's already been triggered?
	    *  This can occur when the associated tag is triggered by multiple sources and there is no unique instancing.
	    */ 	 
        public bool allowMultipleOnActiveEvents;

        /**
	    *	Does this cue trigger its WhileActive event if it's already been triggered?
	    *  This can occur when the associated tag is triggered by multiple sources and there is no unique instancing.
	    */ 	 
        public bool allowMultipleWhileActiveEvents;
        
        private bool hasHandledOnActiveEvent;
        private bool hasHandledWhileActiveEvent;
        private bool hasHandledOnRemoveEvent;
        private float autoDestroyTimer;

        public GameplayCueNotifyActorKey key = GameplayCueNotifyActorKey.empty;
        
        public virtual bool HandlesEvent(GameplayCueEvent type)
        {
	        return true;
        }

        public virtual void HandleGameplayCue(Actor target, GameplayCueEvent type, in GameplayCueParameters parameters, GameplayTag matchTag)
        {
            if (type == GameplayCueEvent.OnActive && !allowMultipleOnActiveEvents && hasHandledOnActiveEvent)
            {
                return;
            }
            
            if (type == GameplayCueEvent.WhileActive && !allowMultipleWhileActiveEvents && hasHandledWhileActiveEvent)
            {
	            return;
            }
            
            if (type == GameplayCueEvent.Removed && hasHandledOnRemoveEvent)
            {
	            return;
            }

            switch (type)
            {
	            case GameplayCueEvent.OnActive:
		            OnActive(target, in parameters);
		            hasHandledOnActiveEvent = true;
		            break;
	            case GameplayCueEvent.WhileActive:
		            WhileActive(target, in parameters);
		            hasHandledWhileActiveEvent = true;
		            break;
	            case GameplayCueEvent.Executed:
		            OnExecuted(target, in parameters);
		            break;
	            case GameplayCueEvent.Removed:
		            OnRemoved(target, in parameters);
		            hasHandledOnRemoveEvent = true;

		            if (autoDestroyOnRemove)
		            {
			            if (autoDestroyDelay > 0)
			            {
				            autoDestroyTimer = autoDestroyDelay;
			            }
			            else
			            {
				            Finished();
			            }
		            }
		            break;
	            default:
		            throw new ArgumentOutOfRangeException(nameof(type), type, null);
            }
        }

        private void Update()
        {
	        if (hasHandledOnRemoveEvent)
	        {
		        autoDestroyTimer -= Time.deltaTime;
		        if (autoDestroyTimer <= 0)
		        {
			        Finished();
		        }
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

        public bool IsPendingRemove()
        {
	        return hasHandledOnRemoveEvent && autoDestroyTimer > 0;
        }

        public virtual void Finished()
        {
	        if (hasHandledWhileActiveEvent && !hasHandledOnRemoveEvent)
	        {
		        OnRemoved(null, GameplayCueParameters.empty);
	        }
	        
            AbilitySystemGlobals.Get().GetGameplayCueManager().NotifyGameplayCueActorFinished(this);
        }

        public void Clear()
        {
            key = GameplayCueNotifyActorKey.empty;
            hasHandledOnActiveEvent = false;
            hasHandledWhileActiveEvent = false;
            hasHandledOnRemoveEvent = false;
            autoDestroyTimer = 0;
            
            gameObject.SetActive(false);
        }

        // il post will generate return value
        protected internal virtual uint GetCode()
        {
	        throw new NotImplementedException();
        }
    }
}