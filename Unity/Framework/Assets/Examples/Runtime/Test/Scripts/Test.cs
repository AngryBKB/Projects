using System;
using System.Collections.Generic;
using Framework.ECS;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using Newtonsoft.Json;
using UnityEngine;

namespace Examples
{
    public class Test : MonoBehaviour
    {
        public Hero hero;
        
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

        public List<int> list = new List<int>();

        //private GameplayTagCountContainer gameplayTagCountContainer;
        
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
            
            var v2 = new LVector3(0.002f, 1.2f, 1.3f);
            // Log.Error(v2.magnitude);
            // Log.Error(v2.normalized);
            
            // var jObject = new JObject {["type"] = 1, ["msg"] = "abc"};
            // Log.Error(jObject.ToString());

            var str = JsonConvert.SerializeObject(v2);
            Log.Debug(str);

            var v4 =  JsonConvert.DeserializeObject<LVector3>(str);
            Log.Debug(v4);

            var r = new LRandom((int)DateTime.Now.Ticks);
            var b = r.InSphere();
            Log.Debug(b);

            var lf = new LFloat(1234);
            var s1 = JsonConvert.SerializeObject(lf);
            Log.Debug(s1);

            var lf1 = JsonConvert.DeserializeObject<LFloat>(s1);
            Log.Debug(lf1.GetRaw());

#if UNITY_EDITOR
            GameplayTagsManager.Instance.Init(GameplayTagAsset.defaultForEditor);
#endif
            
            Log.Debug(gameplayTagContainer.HasTag(gameplayTag));
            
            //Log.Debug(gameplayTagContainer.HasTag(GameplayTag.RequestGameplayTag("X.Y")));

            // gameplayTagCountContainer = new GameplayTagCountContainer();
            // gameplayTagCountContainer.Init();
            // gameplayTagCountContainer.UpdateTagCount(gameplayTag, 10);
            // gameplayTagCountContainer.UpdateTagCount(gameplayTag2, 6);
            // gameplayTagCountContainer.UpdateTagCount(gameplayTagContainer, 5);

            var expression = GameplayTagQueryExpression.AnyExprMatch();
            expression.AddExpr(GameplayTagQueryExpression.AllTagsMatch().AddTag(GameplayTag.RequestGameplayTag("A")));
            expression.AddExpr(GameplayTagQueryExpression.AllTagsMatch().AddTag(GameplayTag.RequestGameplayTag("Ability")));
            var query = GameplayTagQuery.BuildQuery(expression);//GameplayTagQuery.MakeQuery_MatchTag(GameplayTag.RequestGameplayTag("A"));
            var match = gameplayTagContainer.MatchesQuery(query);
            Log.Debug(match);
        }

        private void Start()
        {
            // gameplayTagCountContainer.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            // gameplayTagCountContainer.RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("X"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            // gameplayTagCountContainer.RegisterGenericGameplayEvent(GenericNewOrRemovedEvent, GameplayTagEventType.NewOrRemoved);
            // gameplayTagCountContainer.RegisterGenericGameplayEvent(GenericAnyChange, GameplayTagEventType.AnyCountChange);
            
            hero.GetAbilitySystemComponent().RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            hero.GetAbilitySystemComponent().RegisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            hero.GetAbilitySystemComponent().RegisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            hero.GetAbilitySystemComponent().RegisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);

            hero.GetAbilitySystemComponent().RegisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            hero.GetAbilitySystemComponent().RegisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            hero.GetAbilitySystemComponent().RegisterGameplayAbilityCommitedEvent(OnGameplayAbilityCommitedEvent);
            hero.GetAbilitySystemComponent().RegisterGameplayAbilityActivatedEvent(OnGameplayAbilityActivatedEvent);
            hero.GetAbilitySystemComponent().RegisterGameplayAbilityFailedEvent(OnGameplayAbilityFailedEvent);
            
            hero.GetAbilitySystemComponent().RegisterGameplayEventExplicityEvent(GameplayTag.RequestGameplayTag("A.B"), OnGameplayEventExplicityEvent);
            hero.GetAbilitySystemComponent().RegisterGameplayEventTagContainerEvent(gameplayTagContainer, OnGameplayEventTagContainerEvent);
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

            if (Input.GetKeyDown(KeyCode.Space))
            {
                //gameObject.SetActive(false);
                ObjectBase.Destroy(ae);
            }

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

        private void OnAnyChange(GameplayTag t, int count)
        {
            Log.Debug("OnAnyChange:{0}...{1}", t, count);
        }

        private void NewOrRemoved(GameplayTag t, int count)
        {
            Log.Debug("NewOrRemoved:{0}...{1}", t, count);
        }

        private void GenericNewOrRemovedEvent(GameplayTag t, int count)
        {
            Log.Debug("GenericNewOrRemovedEvent:{0}...{1}", t, count);
        }

        private void GenericAnyChange(GameplayTag t, int count)
        {
            Log.Debug("GenericAnyChange:{0}...{1}", t, count);
        }

        private void OnGameplayAbilityEndedEvent(GameplayAbility ability)
        {
            Log.Debug("{0}:{1}", ability.name, nameof(OnGameplayAbilityEndedEvent));
        }

        private void OnGameplayAbilityEndedWithDataEvent(AbilityEndedData data)
        {
            Log.Debug("{0}:{1}", data.ability.name, nameof(OnGameplayAbilityEndedWithDataEvent));
        }

        private void OnGameplayAbilityCommitedEvent(GameplayAbility ability)
        {
            Log.Debug("{0}:{1}", ability.name, nameof(OnGameplayAbilityCommitedEvent));
        }

        private void OnGameplayAbilityActivatedEvent(GameplayAbility ability)
        {
            Log.Debug("{0}:{1}", ability.name, nameof(OnGameplayAbilityActivatedEvent));
        }

        private void OnGameplayAbilityFailedEvent(GameplayAbility ability, GameplayTagContainer failuerReason)
        {
            Log.Debug("{0}:{1} {2}", ability.name, nameof(OnGameplayAbilityFailedEvent), failuerReason.Count);
            foreach (var gt in failuerReason)
            {
                Log.Debug(gt);
            }
        }

        private void OnGameplayEventExplicityEvent(GameplayEventData data)
        {
            Log.Debug("{0}:{1}", nameof(OnGameplayEventExplicityEvent), data.eventTag.ToString());
        }

        private void OnGameplayEventTagContainerEvent(GameplayTag gt, GameplayEventData data)
        {
            Log.Debug("{0}:{1}, {2}", nameof(OnGameplayEventTagContainerEvent), gt, data.eventTag.ToString());
        }

        private void LateUpdate()
        {
            EntitySystem.current.LateUpdate();
        }

        private void FixedUpdate()
        {
            EntitySystem.current.FixedUpdate();
        }

        private void OnDestroy()
        {
            EntitySystem.current.Destroy();
            
            hero.GetAbilitySystemComponent().UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.NewOrRemoved, NewOrRemoved);
            hero.GetAbilitySystemComponent().UnregisterGameplayTagEvent(GameplayTag.RequestGameplayTag("Ability"), GameplayTagEventType.AnyCountChange, OnAnyChange);
            hero.GetAbilitySystemComponent().UnregisterGenericGameplayTagEvent(GameplayTagEventType.NewOrRemoved, GenericNewOrRemovedEvent);
            hero.GetAbilitySystemComponent().UnregisterGenericGameplayTagEvent(GameplayTagEventType.AnyCountChange, GenericAnyChange);
            
            hero.GetAbilitySystemComponent().UnregisterGameplayAbilityEndedEvent(OnGameplayAbilityEndedEvent);
            hero.GetAbilitySystemComponent().UnregisterGameplayAbilityEndedWithDataEvent(OnGameplayAbilityEndedWithDataEvent);
            hero.GetAbilitySystemComponent().UnregisterGameplayAbilityCommitedEvent(OnGameplayAbilityCommitedEvent);
            hero.GetAbilitySystemComponent().UnregisterGameplayAbilityActivatedEvent(OnGameplayAbilityActivatedEvent);
            hero.GetAbilitySystemComponent().UnregisterGameplayAbilityFailedEvent(OnGameplayAbilityFailedEvent);
            
            hero.GetAbilitySystemComponent().UnregisterGameplayEventExplicityEvent(GameplayTag.RequestGameplayTag("A.B"), OnGameplayEventExplicityEvent);
            hero.GetAbilitySystemComponent().UnregisterGameplayEventTagContainerEvent(gameplayTagContainer, OnGameplayEventTagContainerEvent);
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
            Log.Error("a enable");
        }

        public void OnDisable()
        {
            Log.Error("a disable");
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
            Log.Error("b enable");
        }

        public void OnDisable()
        {
            Log.Error("b disable");
        }
    }
}