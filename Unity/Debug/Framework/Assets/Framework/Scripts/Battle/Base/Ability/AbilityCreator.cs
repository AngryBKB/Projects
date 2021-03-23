using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    public static class AbilityCreator
    {
        public static AbilityBase Create(int id)
        {
            var config = ConfigManager.Instance.GetConfigByID<AbilityConfig>(id);
            if (config == null)
            {
                Debug.LogError($"[AbilityCreator:Create] find ability config failed: {id}");
                return null;
            }

            var type = Type.GetType(config.type);
            if (type == null)
            {
                Debug.LogError($"[AbilityCreator:Create] find ability({id}) type failed: {config.type}");
                return null;
            }

            if (!(Object.Create(type, config) is AbilityBase ability))
            {
                Debug.LogError($"[AbilityCreator:Create] create ability({id}) instance failed: {type}");
                return null;
            }
            
            return ability;
        }
    }
}