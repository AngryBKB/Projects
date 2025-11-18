using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

#if UNITY_EDITOR
using Framework.Core;
using UnityEditor;
#endif

namespace Examples
{
    [DefaultExecutionOrder(-100)]
    public class RPGGameMode : MonoBehaviour
    {
        private GameplayEffect expGameplayEffect;
        
        private void Start()
        {
#if UNITY_EDITOR
            if (!GameApplication.hasInstance)
            {
                GameplayTagsManager.Instance.Init(GameplayTagAsset.defaultForEditor);

                var abilitySystemGlobals = AssetDatabase.LoadAssetAtPath<AbilitySystemGlobals>("Assets/Contents/ScriptableAssets/AbilitySystem/RPGAbilitySystemGlobals.asset");
                abilitySystemGlobals.GetGameplayCueManager().SetGameplayCueNotifyLoader(new GameplayCueNotifyLoaderTest());
                AbilitySystemGlobals.Set(abilitySystemGlobals);

                var rpgSystemGlobals = AssetDatabase.LoadAssetAtPath<RPGSystemGlobals>("Assets/Contents/ScriptableAssets/AbilitySystem/RPGSystemGlobals.asset");
                RPGSystemGlobals.Set(rpgSystemGlobals);
            }
#endif
            
            expGameplayEffect = ScriptableObject.CreateInstance<GameplayEffect>();
            expGameplayEffect.durationPolicy = GameplayEffectDurationType.Instant;

            var modifier = new GameplayModifierInfo();
            modifier.attribute = RPGAttributeSet.GetExpAttribute();
            modifier.modifierOp = GameplayModOp.Add;
            modifier.modifierEvaluationChannel = GameplayModifierEvaluationChannel.Channel0;
            
            modifier.modifierMagnitude = new GameplayEffectModifierMagnitude();
            modifier.modifierMagnitude.setByCallerMagnitude = new SetByCallerFloat() { tag = RPGGameplayTags.SetByCaller_Exp };
            
            expGameplayEffect.modifiers = new GameplayModifierInfo[1] { modifier };

            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Damage, OnRPGDamageMessage);
        }

        private void OnRPGDeathMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var data = (RPGHealthOutData)message.optional;
            var character = (RPGCharacter)message.target;
            var damageInstigator = data.modData.spec.GetContext().GetInstigator();
            Log.Debug($"Death:{gameplayTag} MessageInstigator:{message.instigator}, DamageInstigator:{damageInstigator}, Target:{message.target} Reincarnate:{character.IsReincarnate()}", message.target);
            
            if (gameplayTag == RPGGameplayTags.Event_Death_Post && !character.IsReincarnate())
            {
                var abilitySystemComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(damageInstigator);
                if (abilitySystemComponent != null)
                {
                    var spec = abilitySystemComponent.MakeOutgoingSpec(expGameplayEffect, 1);

                    var exp = Random.Range(1, 6);
                    spec.SetSetByCallerTagMagnitude(RPGGameplayTags.SetByCaller_Exp, exp);
                    abilitySystemComponent.ApplyGameplayEffectSpecToSelf(spec.Get());
                }
            }
        }

        private static void OnRPGSpawnMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Debug($"Spawn:{gameplayTag} {message.target}", message.target);
        }

        private static void OnRPGDamageMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var damageData = (RPGDamageData)message.optional;
            Log.Debug($"Damage:{gameplayTag} instigator:{message.instigator} target:{message.target}, damageData:{damageData}", message.target);
        }

        private void OnDestroy()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Damage, OnRPGDamageMessage);
        }
    }
}