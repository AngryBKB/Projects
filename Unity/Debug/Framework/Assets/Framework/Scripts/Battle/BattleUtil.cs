using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    public static class BattleUtil
    {
        private static readonly Dictionary<int, Type> modifiers = new Dictionary<int, Type>();
        private static readonly Dictionary<string, Type> battleTypes = new Dictionary<string, Type>();

        public static void Init()
        {
            var baseType = typeof(ModifierBase);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes().Where(type => type.IsSubclassOf(baseType));
                foreach (var type in types)
                {
                    var attribute = type.GetCustomAttribute<ModifierLinkAttribute>();
                    if (attribute != null)
                    {
                        modifiers.Add(attribute.id, attribute.type);
                    }
                }
            }
        }

        public static Type GetBattleType(string name)
        {
            if (!battleTypes.TryGetValue(name, out var type))
            {
                type = Type.GetType(name);
                battleTypes.Add(name, type);
            }

            return type;
        }
        
        public static UnitBase CreateUnit(int id)
        {
            var config = ConfigManager.Instance.GetConfigByID<UnitConfig>(id);
            if (config == null)
            {
                Debug.LogError($"[BattleUtil:CreateUnit] find unit config failed: {id}");
                return null;
            }

            var type = GetBattleType(config.type);
            if (type == null)
            {
                Debug.LogError($"[BattleUtil:CreateUnit] find unit({id}) type failed: {config.type}");
                return null;
            }

            if (!(Object.Create(type, config) is UnitBase unit))
            {
                Debug.LogError($"[BattleUtil:CreateUnit] create unit({id}) instance failed: {type}");
                return null;
            }

            var asset = Assets.LoadAsset(config.model, false);
            var go = asset.Instantiate();
            var viewer = go.AddComponent<UnitViewer>();
            viewer.Init(unit, asset);
            unit.viewer = viewer;
            return unit;
        }
        
        public static AbilityBase CreateAbility(int id)
        {
            var config = ConfigManager.Instance.GetConfigByID<AbilityConfig>(id);
            if (config == null)
            {
                Debug.LogError($"[BattleUtil:CreateAbility] find ability config failed: {id}");
                return null;
            }

            var type = GetBattleType(config.type);
            if (type == null)
            {
                Debug.LogError($"[BattleUtil:CreateAbility] find ability({id}) type failed: {config.type}");
                return null;
            }

            if (!(Object.Create(type, config) is AbilityBase ability))
            {
                Debug.LogError($"[BattleUtil:CreateAbility] create ability({id}) instance failed: {type}");
                return null;
            }
            
            return ability;
        }
        
        public static Type GetModifier(int id)
        {
            modifiers.TryGetValue(id, out var modifier);
            return modifier;
        }

        public static ModifierBase CreateModifier(int id, params object[] args)
        {
            var type = GetModifier(id);
            if (!(Object.Create(type, args) is ModifierBase modifier))
            {
                Debug.LogError($"[BattleUtil:CreateModifer] create modifier failed: {id}");
                return null;
            }
            
            return modifier;
        }

        public static void Clear()
        {
            modifiers.Clear();
            battleTypes.Clear();
        }
    }
}