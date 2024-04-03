using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Framework.Core;
using Framework.ECS;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;

namespace Examples
{
    [DefaultExecutionOrder(-200)]
    public class Test : MonoBehaviour
    {
        Entity ae;
        Entity be;

        public LFloat f0 = new LFloat(1100);
        public float f22 = 10.1f;

        public bool enalbeA = true;
        public bool enalbeC = true;

        public GameplayTag gameplayTag;
        
        [GameplayTagFilter(filter = "Ability")]
        public GameplayTag gameplayTag2;
        
        [GameplayTagFilter(filter = "A.B")]
        public GameplayTagContainer gameplayTagContainer;

        public GameplayTagQuery gameplayTagQuery;

        //private GameplayTagCountContainer gameplayTagCountContainer;
        
        public AnimationClip clip;
        public ProjectileMovement projectile;
        public int projectileCount = 10;

        public GameplayModifierInfo1 gameplayModifierInfo1;
        
        private void OnValidate()
        {
            if (Application.isPlaying)
            {
                if (ae == null || be == null)
                {
                    return;
                }

                ae.SetActive(enalbeA);
                be.SetParent(null);
            }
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

            //var v4 =  JsonConvert.DeserializeObject<LVector3>(str);
            //Log.Debug(v4);

            //var r = new LRandom((int)DateTime.Now.Ticks);
            //var b = r.InSphere();
            //Log.Debug(b);

            //var lf = new LFloat(1234);
            //var s1 = JsonConvert.SerializeObject(lf);
            //Log.Debug(s1);

            //var lf1 = JsonConvert.DeserializeObject<LFloat>(s1);
            //Log.Debug(lf1.GetRaw());

#if UNITY_EDITOR
            GameplayTagsManager.Instance.Init(GameplayTagAsset.defaultForEditor);
            
            var abilitySystemGlobals = AssetDatabase.LoadAssetAtPath<AbilitySystemGlobals>("Assets/Contents/ScriptableAssets/AbilitySystemGlobals.asset");
            abilitySystemGlobals.GetGameplayCueManager().SetGameplayCueNotifyLoader(new GameplayCueNotifyLoaderTest());
            AbilitySystemGlobals.Set(abilitySystemGlobals);
            
            var rpgSystemGlobals = AssetDatabase.LoadAssetAtPath<RPGSystemGlobals>("Assets/Contents/ScriptableAssets/RPGSystemGlobals.asset");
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
            //Log.Debug(match);

            XCoroutineManager.Instance.StartCoroutine(TestC());
            
            // var playableGraph = PlayableGraph.Create();
            //
            // playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
            //
            // var playableOutput = AnimationPlayableOutput.Create(playableGraph, "Animation", GetComponent<Animator>());
            //
            // // 将剪辑包裹在可播放项中
            //
            // var clipPlayable = AnimationClipPlayable.Create(playableGraph, clip);
            //
            // // 将可播放项连接到输出
            //
            // var mixerPlayable = AnimationMixerPlayable.Create(playableGraph, 2);
            // playableOutput.SetSourcePlayable(clipPlayable);
            //
            // // 播放该图。
            //
            // playableGraph.Play();

            //var target = GameObject.Find("Cube (1)").transform;
            //projectile.InitTrackingTarget(target, new Vector3(10, 0, 10), 0, 10, 10, 80, 0);
            //projectile.InitHomingTarget(target, new Vector3(0, 0, 10), 50, 10, 20);
            //projectile.Launch();

            InitProjectiles();
            
            unsafe
            {
                var type = typeof(GameplayTagContainer1);
                var size = Marshal.SizeOf(type);
                Log.Debug($"Size: {size} bytes");
            }
        }
        
        //[StructLayout(LayoutKind.Explicit)]
        [Serializable]
        public struct GameplayModifierInfo1
        {
            /** The Attribute we modify or the GE we modify modifies. */
            //[FieldOffset(0)]
            public GameplayAttribute attribute; //16

            //[FieldOffset(16)]
            /** The numeric operation of this modifier: Override, Add, Multiply, etc  */
            public GameplayModOp modifierOp; //4
        
            //[FieldOffset(20)]
            [SerializeField]
            private GameplayModifierEvaluationChannel modifierEvaluationChannel; //4

            /** Magnitude of the modifier */
            //public GameplayEffectModifierMagnitude modifierMagnitude;

            //[FieldOffset(24)]
            public GameplayTagRequirements sourceTags; //48

            //[FieldOffset(136)]
            public GameplayTagRequirements targetTags; //48

            public GameplayModifierEvaluationChannel GetModifierEvaluationChannel()
            {
                if (AbilitySystemGlobals.Get().ShouldAllowGameplayModEvaluationChannels())
                {
                    return modifierEvaluationChannel;
                }

                return GameplayModifierEvaluationChannel.Channel0;
            }
        }

        public struct GameplayTagContainer1
        {
            //private bool isOrdered;

            private List<GameplayTag> gameplayTags;
            
            //internal List<GameplayTag> parentTags;
   
        }

        private void InitProjectiles()
        {
            var target = GameObject.Find("Cube (1)").transform;
            var v = new Vector3(0, 0, 60);
            var per = 90f / projectileCount;
            for (var i = 0; i < projectileCount; i++)
            {
                var p1 = Instantiate(projectile);
                var rotation1 = Quaternion.Euler(0, 0 + (i * per), 0);
                p1.InitTrackingTarget(target, rotation1 * v, 0, 0, 10, 360, 0);
                //p1.InitHomingTarget(target, rotation1 * v, 50, 10, 20);
                p1.Launch();
                p1.onHitEvent += p1.Destroy;

                if (i > 0)
                {
                    var p2 = Instantiate(projectile);
                    var rotation2 = Quaternion.Euler(0, 360 - (i * per), 0);
                    p2.InitTrackingTarget(target, rotation2 * v, 0, 0, 10, 360, 0);
                    //p2.InitHomingTarget(target, rotation2 * v, 50, 10, 20);
                    p2.Launch();
                
                    p2.onHitEvent += p2.Destroy;
                }
            }
        }

        private IEnumerator TestC()
        {
            Debug.LogError(Time.time);
            
            yield return null;
            
            yield return TestC2();
            
            //Debug.LogError(Time.time);

            yield return new XWaitForSeconds(1);
            Debug.LogError(Time.time);

        }
        
        private IEnumerator TestC2()
        {
            yield return new XWaitForSeconds(1);
            Debug.LogError(Time.time);

            yield return XCoroutineManager.Instance.StartCoroutine(TestC3());
        }
        
        private IEnumerator TestC3()
        {
            yield return new XWaitForSeconds(1);
            Debug.LogError(Time.time);
        }
        
        private void Start()
        {
            // gameplayTagCountContainer.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            // gameplayTagCountContainer.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            // gameplayTagCountContainer.RegisterGenericGameplayEvent(GenericNewOrRemovedEvent, GameplayTagEventType.NewOrRemoved);
            // gameplayTagCountContainer.RegisterGenericGameplayEvent(GenericAnyChange, GameplayTagEventType.AnyCountChange);
        }

        private void OnDisable()
        {
            // gameplayTagCountContainer.UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            // gameplayTagCountContainer.UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            // gameplayTagCountContainer.UnregisterGenericGameplayEvent(GenericNewOrRemovedEvent, GameplayTagEventType.NewOrRemoved);
            // gameplayTagCountContainer.UnregisterGenericGameplayEvent(GenericAnyChange, GameplayTagEventType.AnyCountChange);
            
            // hero.GetAbilitySystemComponent().UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            // hero.GetAbilitySystemComponent().UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            // hero.GetAbilitySystemComponent().UnregisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            // hero.GetAbilitySystemComponent().UnregisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);
            //
            // hero.GetAbilitySystemComponent().UnregisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            // hero.GetAbilitySystemComponent().UnregisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            // hero.GetAbilitySystemComponent().UnregisterGameplayAbilityCommitedEvent(OnGameplayAbilityCommitedEvent);
            // hero.GetAbilitySystemComponent().UnregisterGameplayAbilityActivatedEvent(OnGameplayAbilityActivatedEvent);
            // hero.GetAbilitySystemComponent().UnregisterGameplayAbilityFailedEvent(OnGameplayAbilityFailedEvent);
            //
            // hero.GetAbilitySystemComponent().UnregisterGameplayEventExplicityEvent(GameplayTag.RequestGameplayTag("A.B"), OnGameplayEventExplicityEvent);
            // hero.GetAbilitySystemComponent().UnregisterGameplayEventTagContainerEvent(gameplayTagContainer, OnGameplayEventTagContainerEvent);
        }

        private void Update()
        {
            EntitySystem.current.Update();

            // if (Input.GetKeyDown(KeyCode.Space))
            // {
            //     //gameObject.SetActive(false);
            //     ObjectBase.Destroy(ae);
            // }

            // var g = new GameplayTag("X");
            // if (Input.GetKeyDown(KeyCode.Q))
            // {
            //     gameplayTagCountContainer.UpdateTagCount(g, 1);
            // }
            //
            // if (Input.GetKeyDown(KeyCode.W))
            // {
            //     gameplayTagCountContainer.SetTagCount(gameplayTagContainer, 2);
            // }
            //
            // if (Input.GetKeyDown(KeyCode.E))
            // {
            //     gameplayTagCountContainer.SetTagCount(g, 0);
            // }
        }

        private void LateUpdate()
        {
            EntitySystem.current.LateUpdate();
            XCoroutineManager.Instance.Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            EntitySystem.current.FixedUpdate();
        }

        private void OnDestroy()
        {
            EntitySystem.current.Destroy();
        }
    }
    
    public static class MyClass
    {
        public static void A(this Array a)
        {
            
        }  
    }
    
    public class AEntity : Entity
    {
        
    }
    
    public class BEntity : Entity
    {
        
    }

    public class AComponent : ComponentBase, IAwakeSystem, IUpdateSystem, ILateUpdateSystem, IFixedUpdateSystem, IDestroySystem, IEnableSystem, IDisableSystem
    {
        public void Awake()
        {
            //Log.Error("a awake");
        }

        public void Update()
        {
            //Log.Debug(1);
        }

        public void OnDestroy()
        {
            //Log.Error("a destroy");
        }

        public void OnEnable()
        {
            //Log.Error("a enable");
        }

        public void OnDisable()
        {
            //Log.Error("a disable");
            //Destroy(entity.parent);
            //entity.SetParent(null);
        }

        public void LateUpdate()
        {
            
        }

        public void FixedUpdate()
        {
            
        }
    }
    
    public class BComponent : ComponentBase, IAwakeSystem, IDestroySystem, IEnableSystem, IDisableSystem
    {
        public void Awake()
        {
            //Log.Error("b awake");
        }

        public void OnDestroy()
        {
            //Log.Error("b destroy");
        }

        public void OnEnable()
        {
            //Log.Error("b enable");
        }

        public void OnDisable()
        {
            //Log.Error("b disable");
        }
    }
}