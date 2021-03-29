using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;
        private Asset asset;

        public void Init(UnitBase unitBase, Asset ast)
        {
            unit = unitBase;
            asset = ast;
            name = unit.config.name;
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

        public void Destroy()
        {
            UnityEngine.Object.Destroy(gameObject);
        }

        private void OnDestroy()
        {
            asset.Release();
        }
    }
}