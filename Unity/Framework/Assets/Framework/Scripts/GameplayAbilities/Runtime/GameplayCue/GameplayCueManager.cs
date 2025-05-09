using System;
using System.Collections.Generic;
using Framework.Extension;
using Framework.Gameplay;
using Framework.GameplayTags;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    [CreateAssetMenu(menuName = "GameplayAbilities/GameplayCue/GameplayCueManager", fileName = nameof(GameplayCueManager))]
    public class GameplayCueManager : ScriptableObject
    {
        [SerializeField]
        private GameplayCueNotifyMaps[] initMaps = Array.Empty<GameplayCueNotifyMaps>();
        
        [SerializeField]
        private bool syncLoadMissingGameplayCues = true;
        
        private readonly List<GameplayCueNotifyData> gameplayCueNotifies = new List<GameplayCueNotifyData>(32);
        private readonly Dictionary<GameplayTag, int> gameplayCueDataMap = new Dictionary<GameplayTag, int>(32, GameplayTag.comparer);
        private readonly Dictionary<GameplayCueNotifyActorKey, GameplayCueNotify_Actor> notifyActorMap = new Dictionary<GameplayCueNotifyActorKey, GameplayCueNotify_Actor>(32, GameplayCueNotifyActorKey.compare);
        private readonly Dictionary<uint, List<GameplayCueNotify_Actor>> notifyActorCache = new Dictionary<uint, List<GameplayCueNotify_Actor>>();

        private IGameplayCueNotifyLoader gameplayCueNotifyLoader;

        public static readonly GameplayTag gameplayCueBaseTag = new GameplayTag("GameplayCue");

        public void SetGameplayCueNotifyLoader(IGameplayCueNotifyLoader loader)
        {
            gameplayCueNotifyLoader = loader;
        }

        public void Init()
        {
            foreach (var maps in initMaps)
            {
                AddGameplayCueNotifyMaps(maps, true);
            }
            
            BuildGameplayCueDataMap();
        }

        public void AddGameplayCueNotifyMaps(GameplayCueNotifyMaps maps, bool deferBuildDataMap = false)
        {
            foreach (var map in maps.maps)
            {
                var data = new GameplayCueNotifyData
                {
                    gameplayCueTag = map.gameplayCueTag,
                    gameplayCueNotifyPath = map.gameplayCueNotifyPath,
                    parentIndex = -1,
                };

                gameplayCueNotifies.Add(data);
            }

            if (!deferBuildDataMap)
            {
                BuildGameplayCueDataMap();
            }
        }

        private void BuildGameplayCueDataMap()
        {
            gameplayCueDataMap.Clear();
            gameplayCueDataMap.Add(gameplayCueBaseTag, -1);

            var count = gameplayCueNotifies.Count;
            for (var i = 0; i < count; i++)
            {
                gameplayCueDataMap.Add(gameplayCueNotifies[i].gameplayCueTag, i);
            }
            
            var tags = GameplayTagContainerPool.Get();
            gameplayCueBaseTag.GetGameplayTagChilds(ref tags);
            tags.Sort();
            
            foreach (var tag in tags)
            {
                if (gameplayCueDataMap.ContainsKey(tag))
                {
                    continue;
                }

                var parentTag = tag.RequestDirectParent();
                if (!parentTag.IsValid)
                {
                    continue;
                }
                
                if (gameplayCueDataMap.TryGetValue(parentTag, out var parentIndex))
                {
                    gameplayCueDataMap.Add(tag, parentIndex);
                }
            }

            GameplayTagContainerPool.Release(tags);

            for (var i = 0; i < count; i++)
            {
                var data = gameplayCueNotifies[i];
                var parentTag = data.gameplayCueTag.RequestDirectParent();
                while (parentTag.IsValid && parentTag != gameplayCueBaseTag)
                {
                    if (gameplayCueDataMap.TryGetValue(parentTag, out var parentIndex))
                    {
                        data.parentIndex = parentIndex;
                        gameplayCueNotifies[i] = data;
                        break;
                    }

                    parentTag = parentTag.RequestDirectParent();
                }
            }
        }

        public void HandleGameplayCues(Actor target, GameplayTagContainer gameplayCueTags, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            foreach (var gameplayCueTag in gameplayCueTags)
            {
                HandleGameplayCue(target, gameplayCueTag, type, parameters);
            }
        }

        public void HandleGameplayCue(Actor target, GameplayTag gameplayCueTag, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            if (!gameplayCueDataMap.TryGetValue(gameplayCueTag, out var index))
            {
                return;
            }

            HandleGameplayCueInternal(target, index, type, in parameters);
        }

        private void HandleGameplayCueInternal(Actor target, int index, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            if (index < 0 || index >= gameplayCueNotifies.Count)
            {
                return;
            }

            var data = gameplayCueNotifies[index];
            if (data.gameplayCueNotifyClass == null)
            {
                if (!HandleMissingGameplayCue(ref data, target, index, type, in parameters))
                {
                    return;
                }
            }

            if (data.gameplayCueNotifyClass is GameplayCueNotify_Static nonInstancedCue)
            {
                if (nonInstancedCue.HandlesEvent(type))
                {
                    nonInstancedCue.HandleGameplayCue(target, type, in parameters, data.gameplayCueTag);
                    if (!nonInstancedCue.isOverride)
                    {
                        HandleGameplayCueInternal(target, data.parentIndex, type, in parameters);
                    }
                }
                else
                {
                    HandleGameplayCueInternal(target, data.parentIndex, type, in parameters);
                }
            }
            else if (data.gameplayCueNotifyClass is GameplayCueNotify_Actor instancedCue)
            {
                if (instancedCue.HandlesEvent(type))
                {
                    var spawnedInstancedCue = GetInstancedCueActor(target, instancedCue, in parameters);
                    if (spawnedInstancedCue != null)
                    {
                        spawnedInstancedCue.HandleGameplayCue(target, type, in parameters, data.gameplayCueTag);
                        if (!spawnedInstancedCue.isOverride)
                        {
                            HandleGameplayCueInternal(target, data.parentIndex, type, in parameters);
                        }
                    }
                }
                else
                {
                    HandleGameplayCueInternal(target, data.parentIndex, type, in parameters);
                }
            }
        }

        private bool HandleMissingGameplayCue(ref GameplayCueNotifyData data, Actor target, int index, GameplayCueEvent type, in GameplayCueParameters parameters)
        {
            if (gameplayCueNotifyLoader != null)
            {
                if (syncLoadMissingGameplayCues)
                {
                    var loadNotify = gameplayCueNotifyLoader.LoadGameplayCueNotify(data.gameplayCueNotifyPath);
                    if (loadNotify != null)
                    {
                        if (loadNotify is GameplayCueNotify_Static notifyClass)
                        {
                            data.gameplayCueNotifyClass = notifyClass;
                        }
                        else if (loadNotify is GameObject go)
                        {
                            data.gameplayCueNotifyClass = go.GetComponent<GameplayCueNotify_Actor>();
                        }

                        if (data.gameplayCueNotifyClass != null)
                        {
                            gameplayCueNotifies[index] = data;
                            return true;
                        }
                    }

                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("Late load of GameplayCueNotify {0} failed!", data.gameplayCueNotifyPath);
                    }
                }
                else
                {
                    gameplayCueNotifyLoader.LoadGameplayCueNotifyAsync(data.gameplayCueNotifyPath, OnMissingCueAsyncLoadComplete);
                }
            }

            return false;
        }

        private void OnMissingCueAsyncLoadComplete(object notifyClass)
        {
            
        }
        
        private GameplayCueNotify_Actor GetInstancedCueActor(Actor target, GameplayCueNotify_Actor notifyClass, in GameplayCueParameters parameters)
        {
            var key = new GameplayCueNotifyActorKey(target, notifyClass, notifyClass.uniqueInstancePerInstigator ? parameters.GetInstigator() : null, notifyClass.uniqueInstancePerSourceObject ? parameters.GetSource() : null);
            if (!notifyActorMap.TryGetValue(key, out var spawnedCue))
            {
                var code = notifyClass.GetCode();
                var found = false;
                if (notifyActorCache.TryGetValue(code, out var notifyActors))
                {
                    var count = notifyActors.Count;
                    for (var i = 0; i < count; i++)
                    {
                        var notifyActor = notifyActors[i];
                        if (!notifyActor.IsPendingRemove())
                        {
                            spawnedCue = notifyActor;
                            found = true;
                            notifyActors.RemoveAtSwap(i);
                            break;
                        }
                    }

                    if (notifyActors.Count == 0)
                    {
                        ListPool<GameplayCueNotify_Actor>.Release(notifyActors);
                        notifyActorCache.Remove(code);
                    }
                }
                
                if (!found)
                {
                    spawnedCue = Instantiate(notifyClass);
                }

                spawnedCue.key = key;
                var tran = target.transform;
                spawnedCue.transform.SetLocalPositionAndRotation(tran.position, tran.rotation);
                spawnedCue.gameObject.SetActive(true);
                notifyActorMap.Add(key, spawnedCue);
            }

            return spawnedCue;
        }

        public void NotifyGameplayCueActorFinished(GameplayCueNotify_Actor actor)
        {
            ref var key = ref actor.key;
            if (!notifyActorMap.ContainsKey(key))
            {
                Destroy(actor.gameObject);
                return;
            }

            notifyActorMap.Remove(key);

            var code = actor.GetCode();
            if (!notifyActorCache.TryGetValue(code, out var notifyActors))
            {
                notifyActors = ListPool<GameplayCueNotify_Actor>.Get();
                notifyActorCache.Add(code, notifyActors);
            }

            if (!actor.IsPendingRemove())
            {
                actor.Clear();
            }
            
            notifyActors.Add(actor);
        }
    }
}