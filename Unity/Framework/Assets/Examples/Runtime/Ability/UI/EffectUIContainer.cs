using System.Collections.Generic;
using Framework.GameplayAbilities;
using Framework.Pool;
using UnityEngine;

namespace Examples
{
    public class EffectUIContainer : MonoBehaviour
    {
        public Transform effectUIParent;
        public EffectUI effectUIPref;

        private RPGCharacter character;
        private readonly Dictionary<ActiveGameplayEffectHandle, EffectUI> effectUIs = new Dictionary<ActiveGameplayEffectHandle, EffectUI>(8, ActiveGameplayEffectHandle.comparer);
        private readonly List<EffectUI> cachedEffectUIs = new List<EffectUI>(8);

        private void Awake()
        {
            effectUIPref.gameObject.SetActive(false);
        }

        public void OnCharacterChange(RPGCharacter newCharacter)
        {
            UnregisterEvent();

            character = newCharacter;
            RegisterEvent();
            CheckActiveGameplayEffect();
        }
        
        private void RegisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.RegisterActiveGameplayEffectAdded(ActiveGameplayEffectAdded);
            abilitySystemComponent.RegisterActiveGameplayEffectRemoved(ActiveGameplayEffectRemoved);
            abilitySystemComponent.RegisterActiveGameplayEffectStackCountChanged(ActiveGameplayEffectStackCountChanged);
        }

        private void UnregisterEvent()
        {
            if (character == null)
            {
                return;
            }
            
            var abilitySystemComponent = character.GetAbilitySystemComponent();
            abilitySystemComponent.UnregisterActiveGameplayEffectAdded(ActiveGameplayEffectAdded);
            abilitySystemComponent.UnregisterActiveGameplayEffectRemoved(ActiveGameplayEffectRemoved);
            abilitySystemComponent.UnregisterActiveGameplayEffectStackCountChanged(ActiveGameplayEffectStackCountChanged);
        }
        
        public void ActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            if (!CheckCanShowEffect(activeEffect))
            {
                return;
            }
            
            var handle = activeEffect.handle;
            if (!effectUIs.TryGetValue(handle, out var effectUI))
            {
                var cachedCount = cachedEffectUIs.Count;  
                if (cachedCount > 0)
                {
                    var last = cachedCount - 1;
                    effectUI = cachedEffectUIs[last];
                    effectUI.transform.SetAsLastSibling();
                
                    cachedEffectUIs.RemoveAt(last);
                }
                else
                {
                    effectUI = Instantiate(effectUIPref, effectUIParent, false);
                }

                effectUIs.Add(handle, effectUI);
            }
            
            effectUI.InitFrom(activeEffect);
        }

        private void ActiveGameplayEffectStackCountChanged(ActiveGameplayEffect activeEffect, int newCount, int previousCount)
        {
            ActiveGameplayEffectAdded(activeEffect);
        }
        
        public void ActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (!CheckCanShowEffect(activeEffect))
            {
                return;
            }

            var handle = activeEffect.handle;
            if (effectUIs.TryGetValue(handle, out var effectUI))
            {
                effectUIs.Remove(handle);

                effectUI.Clear();
                cachedEffectUIs.Add(effectUI);
            }
        }

        private void CheckActiveGameplayEffect()
        {
            foreach (var effectUI in effectUIs.Values)
            {
                effectUI.Clear();
                cachedEffectUIs.Add(effectUI);
            }
            
            effectUIs.Clear();
            
            if (character == null)
            {
                return;
            }

            var activeEffects = ListPool<ActiveGameplayEffect>.Get();
            character.GetAbilitySystemComponent().FindAllActiveGameplayEffectsWithTag(activeEffects, RPGGameplayTags.Effect, false);
            
            foreach (var activeEffect in activeEffects)
            {
                ActiveGameplayEffectAdded(activeEffect);
            }

            ListPool<ActiveGameplayEffect>.Release(activeEffects);
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var effectUI in effectUIs.Values)
            {
                effectUI.OnUpdate(deltaTime);
            }
        }

        private static bool CheckCanShowEffect(ActiveGameplayEffect activeEffect)
        {
            var spec = activeEffect.spec;
            var effectTag = RPGGameplayTags.Effect;
            if (!spec.GetGameplayEffectTags().HasTag(effectTag) && !spec.dynamicAssetTags.HasTag(effectTag))
            {
                return false;
            }

            var uiHide = RPGGameplayTags.UI_Hide;
            if (spec.GetGameplayEffectTags().HasTag(uiHide) || spec.dynamicAssetTags.HasTag(uiHide))
            {
                return false;
            }

            return true;
        }
        
        public RPGCharacter GetCharacter()
        {
            return character;
        }

        public AbilitySystemComponent GetAbilitySystemComponent()
        {
            return character.GetAbilitySystemComponent();
        }
    }
}