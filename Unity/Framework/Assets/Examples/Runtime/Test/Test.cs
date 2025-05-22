using System;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using UnityEngine;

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

            gameplayTagCountContainer = new GameplayTagCountContainer();
            gameplayTagCountContainer.Init();
            gameplayTagCountContainer.UpdateTagCount(gameplayTag, 10);
            gameplayTagCountContainer.UpdateTagCount(gameplayTag2, 6);
            gameplayTagCountContainer.UpdateTagCount(gameplayTagContainer, 5);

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

            //InitProjectiles();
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
                p1.InitTrackingTarget(target, rotation1 * v, 0, 0, 10, 360);
                //p1.InitHomingTarget(target, rotation1 * v, 50, 10, 20);
                p1.Launch();
                p1.onHitEvent += p1.Destroy;

                if (i > 0)
                {
                    var p2 = Instantiate(projectile);
                    var rotation2 = Quaternion.Euler(0, 360 - i * per, 0);
                    p2.InitTrackingTarget(target, rotation2 * v, 0, 0, 10, 360);
                    //p2.InitHomingTarget(target, rotation2 * v, 50, 10, 20);
                    p2.Launch();
                    p2.onHitEvent += p2.Destroy;
                }
            }
        }
    }
}