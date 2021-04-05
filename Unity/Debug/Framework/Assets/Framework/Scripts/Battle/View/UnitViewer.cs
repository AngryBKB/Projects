using UnityEngine;
using Framework.Core;
using UnityEngine.AI;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        private int groundLayer;
        private Camera viewCamera;
        
        public UnitBase unit;

        private UnitFloatBar floatBar;
        private NavMeshAgent navMeshAgent;

        public void Init(UnitBase unitBase)
        {
            viewCamera = Camera.main;
            groundLayer = 1 << LayerMask.NameToLayer("Ground");
            
            unit = unitBase;
            name = unit.config.name;
            navMeshAgent = GetComponent<NavMeshAgent>();
            unitBase.AddEvent(Constants.Unit_Event_StateChanged, OnUnitStateChange);
    
            floatBar = FloatManager.Instance.Get<UnitFloatBar>("Prefabs/Battle/UnitFloatBar", viewCamera, transform, Vector3.zero, Vector3.up * 20);
            floatBar.SetUnit(unit);
            
            navMeshAgent.updatePosition = false;
            navMeshAgent.updateRotation = false;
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
            
            if (Input.GetMouseButtonDown(1))
            {
                var ray = viewCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hitInfo, 1000, groundLayer))
                {
                    navMeshAgent.destination = hitInfo.point;
                    foreach (var path in navMeshAgent.path.corners)
                    {
                        Log.Error(path);
                    }
                }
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