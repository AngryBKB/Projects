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
        private static readonly Dictionary<int, Type> units = new Dictionary<int, Type>();
        private static readonly Dictionary<int, Type> abilities = new Dictionary<int, Type>();
        private static readonly Dictionary<int, Type> modifiers = new Dictionary<int, Type>();

        public static void Init()
        {
            var unitType = typeof(UnitBase);
            var abilityType = typeof(AbilityBase);
            var modifierType = typeof(ModifierBase);
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var types = assembly.GetTypes();
                foreach (var type in types)
                {
                    if (type.IsSubclassOf(unitType))
                    {
                        var attribute = type.GetCustomAttribute<UnitLinkAttribute>();
                        if (attribute != null)
                        {
                            units.Add(attribute.id, attribute.type);
                        }
                    }
                    else if (type.IsSubclassOf(abilityType))
                    {
                        var attribute = type.GetCustomAttribute<AbilityLinkAttribute>();
                        if (attribute != null)
                        {
                            abilities.Add(attribute.id, attribute.type);
                        }
                    }
                    else if (type.IsSubclassOf(modifierType))
                    {
                        var attribute = type.GetCustomAttribute<ModifierLinkAttribute>();
                        if (attribute != null)
                        {
                            modifiers.Add(attribute.id, attribute.type);
                        }
                    }
                }
            }
        }

        public static Type GetUnitType(int id)
        {
            units.TryGetValue(id, out var unit);
            if (unit == null)
            {
                unit = typeof(UnitHero);
            }
            
            return unit;
        }
        
        public static UnitBase CreateUnit(int id)
        {
            var config = ConfigManager.Instance.GetConfigByID<UnitConfig>(id);
            if (config == null)
            {
                return null;
            }

            var type = GetUnitType(id);
            var obj = Object.Create(type);
            if (obj is UnitBase unit)
            {
                var asset = Assets.LoadAsset(config.model, false);
                var go = asset.Instantiate();
                var viewer = go.AddComponent<UnitViewer>();
                unit.OnInit(config, viewer);
                viewer.Init(unit, asset);
                return unit;
            }
            
            Log.Error($"[BattleUtil:CreateUnit] create unit({id}) instance failed: {type}");
            Object.Destroy(obj);
            return null;
        }
        
        public static Type GetAbilityType(int id)
        {
            abilities.TryGetValue(id, out var ability);
            return ability;
        }
        
        public static AbilityBase CreateAbility(int id, UnitBase parent = null)
        {
            var config = ConfigManager.Instance.GetConfigByID<AbilityConfig>(id);
            if (config == null)
            {
                return null;
            }

            var type = GetAbilityType(id);
            if (type == null)
            {
                Debug.LogError($"[BattleUtil:CreateAbility] find ability({id}) type failed");
                return null;
            }

            var obj = Object.Create(type, parent);
            if (obj is AbilityBase ability)
            {
                ability.OnInit(config);
                return ability;
            }

            Debug.LogError($"[BattleUtil:CreateAbility] create ability({id}) instance failed: {type}");
            Object.Destroy(obj);
            return null;
        }

        public static Type GetModifierType(int id)
        {
            modifiers.TryGetValue(id, out var modifier);
            return modifier;
        }

        public static ModifierBase CreateModifier(int id, UnitBase parent, AbilityBase ability, UnitBase caster, float duration)
        {
            var config = ConfigManager.Instance.GetConfigByID<ModifierConfig>(id);
            if (config == null)
            {
                return null;
            }
                        
            var type = GetModifierType(id);
            var obj = Object.Create(type, parent);
            if (obj is ModifierBase modifier)
            {
                modifier.OnInit(config, ability, caster, duration);
                return modifier;
            }
            
            Debug.LogError($"[BattleUtil:CreateModifer] create modifier failed: {id}");
            Object.Destroy(obj);
            return null;
        }

        public static void Clear()
        {
            units.Clear();
            abilities.Clear();
            modifiers.Clear();
        }
    }
}