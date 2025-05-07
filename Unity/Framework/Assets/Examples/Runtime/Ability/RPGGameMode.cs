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
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Damage, OnRPGDamageMessage, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Damage_Taken, OnRPGDamageTakenMessage, RPGMessageMatch.Exact);
        }

        private static void OnRPGDeathMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var character = (RPGCharacter)message.target;
            Log.Error($"Death:{message.instigator} {message.target} reincarnate:{character.IsReincarnate()}", message.target);
        }

        private static void OnRPGSpawnMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Error($"Spawn:{message.target}", message.target);
        }

        private static void OnRPGDamageMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var damageData = (RPGDamageData)message.optional;
            Log.Error($"Damage:{message.instigator} {message.target}, damageData:{damageData}", message.target);
        }

        private static void OnRPGDamageTakenMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            var damageData = (RPGDamageData)message.optional;
            Log.Error($"DamageTaken:{message.instigator} {message.target}, damageData:{damageData}", message.target);
        }

        private void OnDestroy()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage, RPGMessageMatch.Exact);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage, RPGMessageMatch.Exact);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Damage, OnRPGDamageMessage, RPGMessageMatch.Exact);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Damage_Taken, OnRPGDamageTakenMessage, RPGMessageMatch.Exact);
        }
    }
}