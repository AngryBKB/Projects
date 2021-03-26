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

        [Space(10)]
        public int objectsCount;

        private Object parent;
        private Object child1;
        private Object child2;
        private Object child3;
        
        public void Init(UnitBase unitBase, Asset ast)
        {
            unit = unitBase;
            asset = ast;
            name = unit.config.name;
            
//            parent = Object.Create<Parent>();
//            parent.name = "parent";
//            
//            child1 = Object.Create<Class1>();
//            child1.name = "child1";
//            //child1.Parent = parent;
//            parent.AddChild(child1);
//            
//            child2 = Object.Create<Class2>();
//            child2.name = "child2";
//            //child2.Parent = child1;
//            child1.AddChild(child2);
//            
//            child3 = Object.Create<Class3>();
//            child3.name = "child3";
//            //child3.Parent = parent;
//            parent.AddChild(child3);
        }

        public void Update()
        {
            if (Input.GetKeyDown(KeyCode.L))
            {
                var ability = unit.GetAbilityByIndex(0);
                var level = ability.level;
                Debug.LogError($"set ability level: {level}  {level + 1}");
                ability.level = level + 1;
            }
            
            if (Input.GetKeyDown(KeyCode.Q))
            {
                unit.CastAbilityByIndex(0);
            }

            {
                var ability = unit.GetAbilityByIndex(0);
                state = ability.state;
                left = ability.timer.left;
                duration = ability.timer.duration;

                modifierCount = unit.modifiers.Count;
                if (modifierCount > 0)
                {
                    modifierid = unit.modifiers[0].config.ID;
                    modifierleft = unit.modifiers[0].timer.left;
                    modifierDuration = unit.modifiers[0].timer.duration;
                }
                else
                {
                    modifierid = 0;
                    modifierleft = 0;
                    modifierDuration = 0;
                }

                objectsCount = Object.objects.Count;
            }

//            if (Input.GetKeyDown(KeyCode.C))
//            {
//                //Object.Destroy(child1);
//                ((Class1) child1).a = true;
//            }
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

    public class Parent : Entity
    {
        protected override void OnAwake()
        {
            base.OnAwake();
            ThinkInterval(2);
        }

        protected override bool OnThink()
        {
            Debug.LogError("on think");
            Destroy(this);
            return false;
        }

        protected override void OnDestroy()
        {
            Debug.LogError($"destroy: {name}");
        }
    }

    public class Class1 : Object
    {
        public bool a;

        protected override void OnUpdate()
        {
            if (a)
            {
                Destroy(this);
            }
        }

        protected override void OnDestroy()
        {
            Debug.LogError($"destroy: {name}");
        }
    }

    public class Class2 : Object
    {
        protected override void OnDestroy()
        {
            Debug.LogError($"destroy: {name}");

//            var parent = Parent;
//            var child = parent.GetChild<Class1>();
//            child.Parent = null;
        }
    }
    
    public class Class3 : Object
    {
        protected override void OnDestroy()
        {
            Debug.LogError($"destroy: {name}");

//            var parent = Parent;
//            var child = parent.GetChild<Class1>();
//            child.Parent = null;
        }
    }
}