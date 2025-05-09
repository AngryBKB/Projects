using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-100)]
    public class RPGGameMode : MonoBehaviour
    {
        public void Start()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Damage, OnRPGDamageMessage);
        }

        private static void OnRPGDeathMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var data = (RPGHealthOutData)message.optional;
            var character = (RPGCharacter)message.target;
            Log.Error($"Death:{gameplayTag} MessageInstigator:{message.instigator}, DeathInstigator:{data.modData.spec.GetContext().GetInstigator()}, Target:{message.target} Reincarnate:{character.IsReincarnate()}", message.target);
        }

        private static void OnRPGSpawnMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Error($"Spawn:{gameplayTag} {message.target}", message.target);
        }

        private static void OnRPGDamageMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var damageData = (RPGDamageData)message.optional;
            Log.Error($"Damage:{gameplayTag} instigator:{message.instigator} target:{message.target}, damageData:{damageData}", message.target);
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