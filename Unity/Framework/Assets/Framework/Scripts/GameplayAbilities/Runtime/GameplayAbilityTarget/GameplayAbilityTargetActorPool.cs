using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilityTargetActorPool
    {
        private static readonly GameplayAbilityTargetActorPool instance = new GameplayAbilityTargetActorPool();

        private Transform poolRoot;
        private readonly Dictionary<uint, List<GameplayAbilityTargetActor>> targetActors = new Dictionary<uint, List<GameplayAbilityTargetActor>>();
        
        private GameplayAbilityTargetActorPool()
        {
            var go = new GameObject(nameof(GameplayAbilityTargetActorPool));
            go.SetActive(false);

            go.hideFlags = HideFlags.NotEditable;

            poolRoot = go.transform;
        }

        public static GameplayAbilityTargetActorPool GetInstance()
        {
            return instance;
        }

        public GameplayAbilityTargetActor Get(GameplayAbilityTargetActor targetActorClass)
        {
            GameplayAbilityTargetActor actor = null;
            
            var code = targetActorClass.GetCode();
            if (targetActors.TryGetValue(code, out var actors))
            {
                var count = actors.Count;
                if (count > 0)
                {
                    var last = count - 1;
                    actor = actors[last];
                    actor.transform.SetParent(null);
                    actors.RemoveAt(last);
                }
            }
            
            if (actor == null)
            {
                actor = Object.Instantiate(targetActorClass);
            }

            actor.poolState = GameplayAbilityTargetActorPoolState.Using;
            return actor;
        }

        public void Release(GameplayAbilityTargetActor targetActor)
        {
            if (targetActor == null || targetActor.poolState != GameplayAbilityTargetActorPoolState.Using)
            {
                return;
            }

            var code = targetActor.GetCode();
            if (!targetActors.TryGetValue(code, out var actors))
            {
                actors = new List<GameplayAbilityTargetActor>();
                targetActors.Add(code, actors);
            }

            targetActor.Clear();
            targetActor.poolState = GameplayAbilityTargetActorPoolState.Pooled;
            targetActor.transform.SetParent(poolRoot);
            actors.Add(targetActor);
        }

        public void Dispose()
        {
            targetActors.Clear();
            if (poolRoot != null)
            {
                Object.Destroy(poolRoot.gameObject);
                poolRoot = null;
            }
        }
    }
}