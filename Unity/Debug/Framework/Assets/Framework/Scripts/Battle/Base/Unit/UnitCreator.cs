using System;
using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    public static class UnitCreator
    {
        public static UnitBase Create(int id)
        {
            var config = ConfigManager.Instance.GetConfigByID<UnitConfig>(id);
            if (config == null)
            {
                Debug.LogError($"[UnitCreator:Create] find unit config failed: {id}");
                return null;
            }

            var type = Type.GetType(config.type);
            if (type == null)
            {
                Debug.LogError($"[UnitCreator:Create] find unit({id}) type failed: {config.type}");
                return null;
            }

            if (!(Object.Create(type, config) is UnitBase unit))
            {
                Debug.LogError($"[UnitCreator:Create] create unit({id}) instance failed: {type}");
                return null;
            }

            var asset = Assets.LoadAsset(config.model, false);
            var prefab = asset.prefab;
            var go = UnityEngine.Object.Instantiate(prefab);
            go.name = prefab.name;
            var viewer = go.AddComponent<UnitViewer>();
            viewer.Init(unit, asset);
            unit.viewer = viewer;
            return unit;
        }
    }
}