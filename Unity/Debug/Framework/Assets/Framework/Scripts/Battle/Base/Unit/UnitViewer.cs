using Framework.Core;
using UnityEngine;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;
        public Asset asset;

        public uint state;
        public float left;
        public float duration;

        public void Init(UnitBase unitBase, Asset asset)
        {
            unit = unitBase;
            this.asset = asset;
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                var ability = unit.abilities[0];
                var level = ability.GetLevel();
                Debug.LogError($"set ability level: {level}  {level + 1}");
                ability.SetLevel(level + 1);
            }
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                unit.abilities[0].Spell();
            }

            {
                var ability = unit.abilities[0];
                state = ability.state;
                left = ability.left;
                duration = ability.duration;
            }
        }

        private void OnDestroy()
        {
            asset.Release();
        }
    }
}