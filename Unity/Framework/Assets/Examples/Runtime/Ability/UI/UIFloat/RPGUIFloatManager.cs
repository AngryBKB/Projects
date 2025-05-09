using System;
using System.Collections.Generic;
using Framework.Core;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class RPGUIFloatManager : MonoSingleton<RPGUIFloatManager>
    {
        private readonly Dictionary<RPGCharacter, RPGUIFloat> uiFloats = new Dictionary<RPGCharacter, RPGUIFloat>(4);
        
        protected override void Init()
        {
            var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
            messageSystem.RegisterListener(RPGGameplayTags.Event_Spawn_Post, OnCharacterSpawn, RPGMessageMatch.Exact);
            messageSystem.RegisterListener(RPGGameplayTags.Event_Death_Post, OnCharacterDead, RPGMessageMatch.Exact);
        }

        private void Start()
        {
            var characters = FindObjectsOfType<RPGCharacter>();
            foreach (var character in characters)
            {
                OnCharacterSpawn(character);
            }
        }

        private void OnCharacterSpawn(GameplayTag gameplayTag, in RPGMessage message)
        {
            var character = (RPGCharacter)message.instigator;
            OnCharacterSpawn(character);
        }

        private void OnCharacterSpawn(RPGCharacter character)
        {
            if (uiFloats.ContainsKey(character))
            {
                return;
            }
            
            var uiFloat = (RPGUIFloat)UIFloatManager.Instance.Create();
            uiFloat.SetTarget(character.transform);
            uiFloat.InitCharacter(character);

            uiFloats.Add(character, uiFloat);
        }

        private void OnCharacterDead(GameplayTag gameplayTag, in RPGMessage message)
        {
            var character = (RPGCharacter)message.target;
            OnCharacterDead(character);
        }

        private void OnCharacterDead(RPGCharacter character)
        {
            if (!uiFloats.TryGetValue(character, out var uiFloat))
            {
                return;
            }

            uiFloats.Remove(character);
            UIFloatManager.Instance.Remove(uiFloat);
        }

        protected override void OnDestroy()
        {
            try
            {
                var messageSystem = RPGSystemGlobals.Get().GetMessageSystem();
                messageSystem.UnregisterListener(RPGGameplayTags.Event_Spawn_Post, OnCharacterSpawn, RPGMessageMatch.Exact);
                messageSystem.UnregisterListener(RPGGameplayTags.Event_Death_Post, OnCharacterDead, RPGMessageMatch.Exact);
            }
            catch (Exception e)
            {
                Log.Exception(e);
            }

            base.OnDestroy();
        }
    }
}