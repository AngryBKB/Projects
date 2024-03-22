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
            RPGSystemGlobals.Get().GetMessageSystem().RegisterListener(RPGGameplayTags.Event_Death, OnRPGMessage, RPGMessageMatch.Exact);
        }
        
        public void OnRPGMessage(GameplayTag gameplayTag, in RPGMessage message)
        {
            Log.Error(message.instigator.ToString());
        }

        private void OnDestroy()
        {
            RPGSystemGlobals.Get().GetMessageSystem().UnregisterListener(RPGGameplayTags.Event_Death, OnRPGMessage, RPGMessageMatch.Exact);
        }
    }
}