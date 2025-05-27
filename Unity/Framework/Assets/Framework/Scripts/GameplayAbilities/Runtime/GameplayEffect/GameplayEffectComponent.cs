using UnityEngine;

namespace Framework.GameplayAbilities
{
	public abstract class GameplayEffectComponent : ScriptableObject
	{
		public virtual void OnEnabledFrom(GameplayEffect owner)
		{
			
		}
		
		/**
		 * Can the GameplayEffectSpec apply to the passed-in ASC?  All Components of the GE must return true, or a single one can return false to prohibit the application.
		 * Note: Application and Inhibition are two separate things.  If a GE can apply, we then either Add it (if it has duration/prediction) or Execute it (if it's instant).
		 */
		public virtual bool CanGameplayEffectApply(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
			return true;
		}

		/**
	     * Called when a Gameplay Effect is Added to the ActiveGameplayEffectsContainer.  GE's are added to that container when they have duration (or are predicting locally).
		 * Note: This also occurs as a result of replication (e.g. when the server replicates a GE to the owning client -- including the 'duplicate' GE after a prediction).
	     * Return if the effect should remain active, or false to inhibit.  Note: Inhibit does not remove the effect (it remains added but dormant, waiting to uninhibit).
	     */
		public virtual bool OnActiveGameplayEffectAdded(ActiveGameplayEffectsContainer activeGameplayEffects, ActiveGameplayEffect activeEffect)
		{
			return true;
		}

		public virtual void OnActiveGameplayEffectRemoved(ActiveGameplayEffectsContainer activeGameplayEffects, ActiveGameplayEffect activeEffect)
		{
		}

		/**
		 * Called when a Gameplay Effect is executed.  GE's can only Execute on ROLE_Authority.  GE's only Execute when they're applying an instant effect (otherwise they're added to the ActiveGameplayEffectsContainer).
		 * Note: Periodic effects Execute every period (and are also added to ActiveGameplayEffectsContainer).  One may think of this as periodically executing an instant effect (and thus can only happen on the server).
		 */
		public virtual void OnGameplayEffectExecuted(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
		}

		/**
		 * Called when a Gameplay Effect is initially applied, or stacked.  GE's are 'applied' in both cases of duration or instant execution.  This call does not happen periodically, nor through replication.
		 * One should favor this function over OnActiveGameplayEffectAdded & OnGameplayEffectExecuted (but all multiple may be used depending on the case).
		 */
		public virtual void OnGameplayEffectApplied(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
		}
	}
}