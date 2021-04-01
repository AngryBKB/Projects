using UnityEngine;
using Framework.Core;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;

        private UnitFloatBar floatBar;

        public void Init(UnitBase unitBase)
        {
            unit = unitBase;
            name = unit.config.name;
            unitBase.AddEvent(Constants.Unit_Event_StateChanged, OnUnitStateChange);
    
            floatBar = FloatManager.Instance.Get<UnitFloatBar>("Prefabs/Battle/UnitFloatBar", Camera.main, transform, Vector3.zero, Vector3.up * 20);
            floatBar.SetUnit(unit);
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
            FloatManager.Instance.Release(floatBar);
            UnityEngine.Object.Destroy(gameObject);
            unit.RemoveEvent(Constants.Unit_Event_StateChanged, OnUnitStateChange);
        }
    }
}