using UnityEngine;
using Framework.Core;
using UnityEngine.AI;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;

        private UnitFloatBar floatBar;
        private NavMeshAgent navMeshAgent;

        public void Init(UnitBase unitBase)
        {
            unit = unitBase;
            name = unit.config.name;
            navMeshAgent = GetComponent<NavMeshAgent>();
            unitBase.AddEvent(Constants.Unit_Event_StateChanged, OnUnitStateChange);
    
            floatBar = FloatManager.Instance.Get<UnitFloatBar>("Prefabs/Battle/UnitFloatBar", Camera.main, transform, Vector3.zero, Vector3.up * 20);
            floatBar.SetUnit(unit);

            navMeshAgent.destination = Vector3.zero;
            var navPath = navMeshAgent.path;
            //navPath.corners;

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