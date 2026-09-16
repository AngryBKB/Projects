using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.GameplayTags;
using Framework.Logger;

namespace Examples
{
    public class RPGUIFloatManager : MonoSingleton<RPGUIFloatManager>
    {
        private readonly Dictionary<RPGUnit, RPGUIFloat> uiFloats = new Dictionary<RPGUnit, RPGUIFloat>(4);
        
        protected override void Init()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn_Spawned, OnUnitSpawn, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death_Died, OnUnitDead, RPGMessageMatch.Exact);
        }

        private void Start()
        {
            var units = FindObjectsOfType<RPGUnit>();
            foreach (var unit in units)
            {
                OnUnitSpawn(unit);
            }
        }

        private void OnUnitSpawn(GameplayTag gameplayTag, in RPGMessage message)
        {
            var unit = (RPGUnit)message.instigator;
            OnUnitSpawn(unit);
        }

        private void OnUnitSpawn(RPGUnit unit)
        {
            if (uiFloats.ContainsKey(unit))
            {
                return;
            }
            
            var uiFloat = (RPGUIFloat)UIFloatManager.Instance.Create();
            uiFloat.SetTarget(unit.transform);
            uiFloat.InitUnity(unit);

            uiFloats.Add(unit, uiFloat);
        }

        private void OnUnitDead(GameplayTag gameplayTag, in RPGMessage message)
        {
            var unit = (RPGUnit)message.target;
            OnUnitDead(unit);
        }

        private void OnUnitDead(RPGUnit unit)
        {
            if (!uiFloats.TryGetValue(unit, out var uiFloat))
            {
                return;
            }

            uiFloats.Remove(unit);
            UIFloatManager.Instance.Remove(uiFloat);
        }

        protected override void OnDestroy()
        {
            try
            {
                var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
                messageSystem.UnregisterListener(RPGGameplayTags.Event_Spawn_Spawned, OnUnitSpawn, RPGMessageMatch.Exact);
                messageSystem.UnregisterListener(RPGGameplayTags.Event_Death_Died, OnUnitDead, RPGMessageMatch.Exact);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }

            base.OnDestroy();
        }
    }
}