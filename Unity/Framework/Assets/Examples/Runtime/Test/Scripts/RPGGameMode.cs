using Framework.Core;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    [DefaultExecutionOrder(-100)]
    public class RPGGameMode : MonoBehaviour
    {
        public void Awake()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage, RPGMessageMatch.Exact);
        }
        
        public void OnRPGDeathMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Error("Death:{0} {1}", message.instigator, message.target);
        }
        
        public void OnRPGSpawnMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Error("Spawn:{0}", message.target);
        }

        private void OnDestroy()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Death, OnRPGDeathMessage, RPGMessageMatch.Exact);
            messageSystem.UnregisterListener(RPGGameplayTags.Event_Spawn, OnRPGSpawnMessage, RPGMessageMatch.Exact);
        }
    }
}