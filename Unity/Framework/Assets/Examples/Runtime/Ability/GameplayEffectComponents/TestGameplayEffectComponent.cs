using Framework.GameplayAbilities;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/GameplayEffectComponents/TestGameplayEffectComponent", fileName = nameof(TestGameplayEffectComponent))]
    public class TestGameplayEffectComponent : GameplayEffectComponent
    {
	    public override void OnEnabledFrom(GameplayEffect owner)
	    {
		    Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(OnEnabledFrom));
	    }

	    public override bool CanGameplayEffectApply(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
			Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(CanGameplayEffectApply));
			return true;
		}

		public override bool OnActiveGameplayEffectAdded(ActiveGameplayEffectsContainer activeGameplayEffects, ActiveGameplayEffect activeEffect)
		{
			Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(OnActiveGameplayEffectAdded));
			return true;
		}

		public override void OnActiveGameplayEffectRemoved(ActiveGameplayEffectsContainer activeGameplayEffects, ActiveGameplayEffect activeEffect)
		{
			Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(OnActiveGameplayEffectRemoved));
		}

		public override void OnGameplayEffectExecuted(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
			Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(OnGameplayEffectExecuted));
		}

		public override void OnGameplayEffectApplied(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
		{
			Log.DebugFormat("{0}:{1}", nameof(TestGameplayEffectComponent), nameof(OnGameplayEffectApplied));
		}
    }
}