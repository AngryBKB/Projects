using System;
using System.Collections;
using System.Collections.Generic;
using Framework.ActionLists;
using Framework.Core;
using Framework.Core.Game;
using Framework.EntityComponent;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using Framework.Pool;
using UnityEngine;
using UnityEngine.InputSystem;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Examples
{
    [DefaultExecutionOrder(-200)]
    public class Test : MonoBehaviour
    {
        public LFloat f0 = new LFloat(1100);
        public float f22 = 10.1f;

        public GameplayTag gameplayTag;
        
        [GameplayTagFilter(filter = "Ability")]
        public GameplayTag gameplayTag2;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        public GameplayTagQuery gameplayTagQuery;

        private GameplayTagCountContainer gameplayTagCountContainer;

        public TestA testA;
        
        public AnimationClip clip;
        public ProjectileMovement projectile;
        public int projectileCount = 10;

        [Serializable]
        public class TestA
        {
            public GameplayTag gameplayTag;
            public GameplayTagContainer gameplayTagContainer;
            public GameplayAttribute gameplayAttribute;

            public TestB testB;
        }
        
        [Serializable]
        public class TestB
        {
            public GameplayTag gameplayTag;
            public GameplayTagContainer gameplayTagContainer;
            public GameplayAttribute gameplayAttribute;
        }
        
        private void Awake()
        {
            //Log.logEnabled = false;
            // ae = new AEntity();
            // ae.SetActive(false);
            // be = new BEntity();
            //
            // be.AddComponent<AComponent>();
            // be.AddComponent<BComponent>();
            // be.SetParent(ae);

            // var f1 = new LFloat(1100);
            // var f2 = new LFloat(1200);
            // var f3 = 1 / f1;

            //var v1 = new Vector3(1.1f, 1.2f, 1.3f);
            // Log.Error(v1.magnitude);
            // Log.Error(v1.normalized.ToString("0.00000"));
            
            //var v2 = new LVector3(0.002f, 1.2f, 1.3f);
            // Log.Error(v2.magnitude);
            // Log.Error(v2.normalized);
            
            // var jObject = new JObject {["type"] = 1, ["msg"] = "abc"};
            // Log.Error(jObject.ToString());

            //var str = JsonConvert.SerializeObject(v2);
            //Log.Debug(str);

            //var v4 = JsonConvert.DeserializeObject<LVector3>(str);
            //Log.Debug(v4);

            //var r = new LRandom((int)DateTime.Now.Ticks);
            //var b = r.InSphere();
            //Log.Debug(b);

            //var lf = new LFloat(1234);
            //var s1 = JsonConvert.SerializeObject(lf);
            //Log.Debug(s1);

            //var lf1 = JsonConvert.DeserializeObject<LFloat>(s1);
            //Log.Debug(lf1.GetRaw());

//             if (GameApplication.hasInstance)
//             {
//                 enabled = false;
//                 return;
//             }
//
            GenericTeamUtils.SetupDefaultSolver();
#if UNITY_EDITOR
            GameplayTagsManager.Instance.Init(GameplayTagAsset.defaultForEditor);
            
            var abilitySystemGlobals = AssetDatabase.LoadAssetAtPath<AbilitySystemGlobals>("Assets/Contents/ScriptableAssets/AbilitySystem/RPGAbilitySystemGlobals.asset");
            abilitySystemGlobals.GetGameplayCueManager().SetGameplayCueNotifyLoader(new GameplayCueNotifyLoaderTest());
            AbilitySystemGlobals.Set(abilitySystemGlobals);
            
            var rpgSystemGlobals = AssetDatabase.LoadAssetAtPath<RPGSystemGlobals>("Assets/Contents/ScriptableAssets/AbilitySystem/RPGSystemGlobals.asset");
            RPGSystemGlobals.Set(rpgSystemGlobals);
#endif

            //Log.Debug(gameplayTagContainer.HasTag(gameplayTag));
            
            //Log.Debug(gameplayTagContainer.HasTag(GameplayTag.RequestGameplayTag("X.Y")));

            // gameplayTagCountContainer = new GameplayTagCountContainer();
            // gameplayTagCountContainer.Init();
            // gameplayTagCountContainer.UpdateTagCount(gameplayTag, 10);
            // gameplayTagCountContainer.UpdateTagCount(gameplayTag2, 6);
            // gameplayTagCountContainer.UpdateTagCount(gameplayTagContainer, 5);

            // var expression = GameplayTagQueryExpression.AnyExprMatch();
            // expression.AddExpr(GameplayTagQueryExpression.AllTagsMatch().AddTag(GameplayTag.RequestGameplayTag("A")));
            // expression.AddExpr(GameplayTagQueryExpression.AllTagsMatch().AddTag(GameplayTag.RequestGameplayTag("Ability")));
            // var query = GameplayTagQuery.BuildQuery(expression);//GameplayTagQuery.MakeQuery_MatchTag(GameplayTag.RequestGameplayTag("A"));
            // var match = gameplayTagContainer.MatchesQuery(query);
            // Log.Debug(match);

            //var target = GameObject.Find("Cube (1)").transform;
            //projectile.InitTrackingTarget(target, new Vector3(10, 0, 10), 0, 10, 10, 80, 0);
            //projectile.InitHomingTarget(target, new Vector3(0, 0, 10), 50, 10, 20);
            //projectile.Launch();

            // var ea = new Entity("ea");
            // var eb = new Entity("eb");
            // var ec = new Entity("ec");
            //
            // eb.SetParent(ea);
            // ec.SetParent(eb);
            //
            // ea.SetActive(false);
            // ec.SetParent(ea);

            var a = new ActionList();
            a.Add(TT);
            
            a.Invoke();
        }

        private void TT()
        {
            Log.DebugFormat("TT");
        }

        private void Update()
        {
            if (ExampleInput.KeyPressed(Key.Space))
            {
                var l = new List<IUIOperate>();
                l.Add(new UINet());
                l.Add(new UILoad());
                l.Add(new UIIns());
                
                StartCoroutine(RunUI(l));
            }
        }

        private IEnumerator RunUI(List<IUIOperate> operates)
        {
            Debug.LogErrorFormat("start:{0}", Time.frameCount);

            for (var i = 0; i < operates.Count; i++)
            {
                var o = operates[i];
                o.Operate();
                while (!o.isDone)
                {
                    yield return null;
                }
            }
            
            Debug.LogErrorFormat("end:{0}", Time.frameCount);
        }
        
        public abstract class IUIOperate : Operation
        {
            public abstract void Operate();
        }

        public class UINet : IUIOperate
        {
            public override void Operate()
            {
                isDone = true;
                Debug.LogErrorFormat("UINet {0}", Time.frameCount);
            }
        }
        
        public class UILoad : IUIOperate
        {
            public override void Operate()
            {
                FindObjectOfType<Test>().StartCoroutine(Done());
            }

            private IEnumerator Done()
            {
                yield return new WaitForSeconds(0.1f);
                isDone = true;
                Debug.LogErrorFormat("UILoad {0}", Time.frameCount);

            }
        }
        
        public class UIIns : IUIOperate
        {
            public override void Operate()
            {
                isDone = true;
                Debug.LogErrorFormat("UIIns {0}", Time.frameCount);
            }
        }
    }
}