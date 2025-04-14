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
        private readonly List<EffectUI> effectUIs = new List<EffectUI>(8);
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
        }
        
        public void ActiveGameplayEffectAdded(ActiveGameplayEffect activeEffect)
        {
            if (!CheckCanShowEffect(activeEffect))
            {
                return;
            }
            
            EffectUI effectUI;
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
            
            effectUI.gameObject.SetActive(true);
            effectUI.InitFrom(activeEffect);
            
            effectUIs.Add(effectUI);
        }
        
        public void ActiveGameplayEffectRemoved(ActiveGameplayEffect activeEffect)
        {
            if (!CheckCanShowEffect(activeEffect))
            {
                return;
            }
            
            for (var i = 0; i < effectUIs.Count; i++)
            {
                var effectUI = effectUIs[i];
                if (effectUI.GetActiveEffect() == activeEffect)
                {
                    effectUI.Clear();
                    effectUI.gameObject.SetActive(false);
                    effectUIs.RemoveAt(i);
                    cachedEffectUIs.Add(effectUI);
                    break;
                }
            }
        }

        private void CheckActiveGameplayEffect()
        {
            foreach (var activeEffectUI in effectUIs)
            {
                activeEffectUI.Clear();
                activeEffectUI.gameObject.SetActive(false);
            }
            
            cachedEffectUIs.AddRange(effectUIs);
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
            foreach (var effectUI in effectUIs)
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