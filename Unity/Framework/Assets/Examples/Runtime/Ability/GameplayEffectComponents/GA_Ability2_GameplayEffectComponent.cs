using System.Collections.Generic;
using Framework.GameplayAbilities;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "GameplayAbilities/Custom/GameplayEffectComponents/GA_Ability2_GameplayEffectComponent", fileName = nameof(GA_Ability2_GameplayEffectComponent))]
    public class GA_Ability2_GameplayEffectComponent : GameplayEffectComponent
    {
        [SerializeField]
        private GameplayEffect gameplayEffect;
        
        private static readonly Dictionary<GameplayEffectSpec, HashSet<ActiveGameplayEffectHandle>> cachedEffectHandles = new Dictionary<GameplayEffectSpec, HashSet<ActiveGameplayEffectHandle>>();
        
        public override void OnGameplayEffectExecuted(ActiveGameplayEffectsContainer activeGameplayEffects, GameplayEffectSpec spec)
        {
            var owner = activeGameplayEffects.GetOwner();
            var applySpec = new GameplayEffectSpec();
            applySpec.InitializeFromLinkedSpec(gameplayEffect, spec);
            var handle = owner.ApplyGameplayEffectSpecToSelf(applySpec);
            if (!handle.isValid)
            {
                return;
            }
            
            if (!cachedEffectHandles.TryGetValue(spec, out var handles))
            {
                handles = CachePool.Get<HashSet<ActiveGameplayEffectHandle>>(nameof(GA_Ability2_GameplayEffectComponent));
                if (handles == null)
                {
                    handles = new HashSet<ActiveGameplayEffectHandle>(ActiveGameplayEffectHandle.comparer);
                }
                
                cachedEffectHandles.Add(spec, handles);
            }

            handles.Add(handle);
        }

        public override void OnActiveGameplayEffectRemoved(ActiveGameplayEffectsContainer activeGameplayEffects, ActiveGameplayEffect activeEffect)
        {
            var spec = activeEffect.spec;
            if (!cachedEffectHandles.TryGetValue(spec, out var handles))
            {
                return;
            }

            var owner = activeGameplayEffects.GetOwner();
            foreach (var handle in handles)
            {
                owner.RemoveActiveGameplayEffect(handle);
            }
            
            handles.Clear();
            CachePool.Cache(nameof(GA_Ability2_GameplayEffectComponent), handles);
            
            cachedEffectHandles.Remove(spec);
        }
    }
}