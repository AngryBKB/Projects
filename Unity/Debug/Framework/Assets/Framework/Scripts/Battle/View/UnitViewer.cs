using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;
        private Asset asset;

        private HpBar hpBar;

        public void Init(UnitBase unitBase, Asset ast)
        {
            asset = ast;
            unit = unitBase;
            name = unit.config.name;
            unitBase.AddEvent(Constants.Unit_Event_StateChange, OnUnitStateChange);
        }

        private static void OnUnitStateChange(object[] args)
        {
            var oldStates = (uint) args[0];
            var newStates = (uint) args[1];
            Log.Error($"state changed: {oldStates} -- {newStates}");
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                var ability = unit.GetAbilityByIndex(0);
                var level = ability.level;
                Log.Error($"set ability level: {level}  {level + 1}");
                ability.level += 1;
            }
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                unit.CastAbilityByIndex(0);
            }
        }

        public virtual void Destroy()
        {
            asset.Release();
            UnityEngine.Object.Destroy(gameObject);
            unit.RemoveEvent(Constants.Unit_Event_StateChange, OnUnitStateChange);
        }
    }
}