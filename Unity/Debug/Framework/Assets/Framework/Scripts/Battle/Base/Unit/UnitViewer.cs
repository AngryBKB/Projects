using Framework.Core;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Framework.Battle
{
    [DisallowMultipleComponent]
    public class UnitViewer : MonoBehaviour
    {
        public UnitBase unit;
        private Asset asset;
        
        public uint state;
        public float left;
        public float duration;

        public int modifierCount;
        
        [Space(10)]
        public float modifierid;
        public float modifierleft;
        public float modifierDuration;

        public void Init(UnitBase unitBase, Asset ast)
        {
            unit = unitBase;
            asset = ast;
            name = unit.unitConfig.name;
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
                left = ability.timer.left;
                duration = ability.timer.duration;

                modifierCount = unit.modifiers.Count;
                if (modifierCount > 0)
                {
                    modifierid = unit.modifiers[0].id;
                    modifierleft = unit.modifiers[0].timer.left;
                    modifierDuration = unit.modifiers[0].timer.duration;
                }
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