using System.Collections.Generic;
using Framework.GameplayAbilities;
using UnityEngine;

namespace Examples
{
    public class RPGGameplayAbilityPool
    {
        public static readonly RPGGameplayAbilityPool Instance = new RPGGameplayAbilityPool();

        private readonly Dictionary<int, List<GameplayAbility>> pooledBySourceId = new Dictionary<int, List<GameplayAbility>>();
        private readonly Dictionary<int, int> instanceIdToSourceId = new Dictionary<int, int>();
        private readonly HashSet<int> usingInstanceIds = new HashSet<int>();

        private RPGGameplayAbilityPool()
        {
            
        }

        public GameplayAbility Get(GameplayAbility source)
        {
            if (source == null)
            {
                return null;
            }

            var sourceId = source.GetInstanceID();
            if (pooledBySourceId.TryGetValue(sourceId, out var abilities))
            {
                while (abilities.Count > 0)
                {
                    var last = abilities.Count - 1;
                    var instance = abilities[last];
                    abilities.RemoveAt(last);
                    if (instance != null)
                    {
                        instance.ResetForPool();
                        usingInstanceIds.Add(instance.GetInstanceID());
                        return instance;
                    }
                }
            }

            var created = Object.Instantiate(source);
            var createdId = created.GetInstanceID();
            instanceIdToSourceId[createdId] = sourceId;
            usingInstanceIds.Add(createdId);
            return created;
        }

        public void Release(GameplayAbility instance)
        {
            if (instance == null)
            {
                return;
            }

            var instanceId = instance.GetInstanceID();
            if (!usingInstanceIds.Remove(instanceId))
            {
                return;
            }

            if (!instanceIdToSourceId.TryGetValue(instanceId, out var sourceId))
            {
                Object.Destroy(instance);
                return;
            }

            instance.ResetForPool();

            if (!pooledBySourceId.TryGetValue(sourceId, out var abilities))
            {
                abilities = new List<GameplayAbility>();
                pooledBySourceId.Add(sourceId, abilities);
            }

            abilities.Add(instance);
        }
    }
}
