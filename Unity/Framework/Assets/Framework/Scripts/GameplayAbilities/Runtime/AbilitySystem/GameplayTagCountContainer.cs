using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    [Serializable]
    public struct GameplayTagCountContainer
    {
        public struct DelegateInfo
        {
            public GameplayEffectTagCountChangedDelegate onNewOrRemove;
            public GameplayEffectTagCountChangedDelegate onAnyChanged;
        }
        
        public struct DeferredChangeEvent
        {
            public GameplayEffectTagCountChangedDelegate changedEvent;
            public GameplayTag tag;
            public int count;

            [MethodImpl((MethodImplOptions)256)]
            public void Execute()
            {
                if (changedEvent != null)
                {
                    changedEvent.Invoke(tag, count);
                }
            }
        }

        private Dictionary<GameplayTag, int> gameplayTagCountMap;
        private Dictionary<GameplayTag, int> explicitTagCountMap;
        private Dictionary<GameplayTag, DelegateInfo> gameplayTagEventMap;
        private GameplayTagContainer explicityTags;
        private DelegateInfo onTagChangeEvent;

        public void Init()
        {
            gameplayTagCountMap = new Dictionary<GameplayTag, int>(GameplayTag.comparer);
            explicitTagCountMap = new Dictionary<GameplayTag, int>(GameplayTag.comparer);
            gameplayTagEventMap = new Dictionary<GameplayTag, DelegateInfo>(GameplayTag.comparer);
            explicityTags = new GameplayTagContainer();
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasMatchingGameplayTag(GameplayTag tag)
        {
            return GetGameplayTagCountInternal(tag) > 0;
        }

        [MethodImpl((MethodImplOptions)256)]
        public bool HasAllMatchingGameplayTags(GameplayTagContainer tagContainer)
        {
            if (tagContainer.Count == 0)
            {
                return true;
            }

            var allMatch = true;
            foreach (var tag in tagContainer)
            {
                if (GetGameplayTagCountInternal(tag) <= 0)
                {
                    allMatch = false;
                    break;
                }
            }
            
            return allMatch;
        }
        
        //[MethodImpl((MethodImplOptions)256)]
        public bool HasAnyMatchingGameplayTags(GameplayTagContainer tagContainer)
        {
            if (tagContainer.Count == 0)
            {
                return false;
            }

            var anyMatch = false;
            foreach (var tag in tagContainer)
            {
                if (GetGameplayTagCountInternal(tag) > 0)
                {
                    anyMatch = true;
                    break;
                }
            }
            
            return anyMatch;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public bool UpdateTagCount(GameplayTag tag, int countDelta)
        {
            if (countDelta != 0)
            {
                return UpdateTagMapInternal(tag, countDelta);
            }

            return false;
        }

        public bool SetTagCount(GameplayTag tag, int count)
        {
            explicitTagCountMap.TryGetValue(tag, out var existCount);
            var countDelta = count - existCount;
            if (countDelta != 0)
            {
                return UpdateTagMapInternal(tag, countDelta);
            }
            
            return false;
        }

        public int GetTagCount(GameplayTag gameplayTag)
        {
            gameplayTagCountMap.TryGetValue(gameplayTag, out var count);
            return count;
        }

        //[MethodImpl((MethodImplOptions)256)]
        public void UpdateTagCount(GameplayTagContainer tags, int countDelta)
        {
            if (countDelta == 0)
            {
                return;
            }

            var updateAny = false;
            var deferredChangeEventCaches = ListPool<DeferredChangeEvent>.Get(8);

            foreach (var tag in tags)
            {
                updateAny |= UpdateTagMapDeferredParentRemoval_Internal(tag, countDelta, deferredChangeEventCaches);
            }

            if (updateAny && countDelta < 0)
            {
                explicityTags.FillParentTags();
            }
            
            foreach (var deferredChangeEvent in deferredChangeEventCaches)
            {
                deferredChangeEvent.Execute();
            }

            ListPool<DeferredChangeEvent>.Release(deferredChangeEventCaches);
        }

        public void SetTagCount(GameplayTagContainer tags, int count)
        {
            var updateAny = false;
            var deferredChangeEventCaches = ListPool<DeferredChangeEvent>.Get(8);

            foreach (var tag in tags)
            {
                explicitTagCountMap.TryGetValue(tag, out var existCount);
                var countDelta = count - existCount;
                if (countDelta != 0)
                {
                    var updated = UpdateTagMapDeferredParentRemoval_Internal(tag, countDelta, deferredChangeEventCaches);
                    updateAny |= updated && countDelta < 0;
                }
            }
            
            if (updateAny)
            {
                explicityTags.FillParentTags();
            }
            
            foreach (var deferredChangeEvent in deferredChangeEventCaches)
            {
                deferredChangeEvent.Execute();
            }

            ListPool<DeferredChangeEvent>.Release(deferredChangeEventCaches);
        }

        public void NotifyStackCountChange(GameplayTag gameplayTag)
        {
            var tags = GameplayTagContainerPool.Get();
            gameplayTag.GetGameplayTagParents(ref tags);
            foreach (var tag in tags)
            {
                if (gameplayTagEventMap.TryGetValue(tag, out var delegateInfo))
                {
                    gameplayTagCountMap.TryGetValue(tag, out var count);
                    delegateInfo.onAnyChanged?.Invoke(tag, count);
                }
            }

            GameplayTagContainerPool.Release(tags);
        }
        
        private bool UpdateTagMapInternal(GameplayTag tag, int countDelta)
        {
            if (!UpdateExplicitTags(tag, countDelta))
            {
                return false;
            }

            var deferredChangeEventCaches = ListPool<DeferredChangeEvent>.Get(8);

            var significantChange = GatherTagChangeDelegates(tag, countDelta, deferredChangeEventCaches);
            foreach (var deferredChangeEvent in deferredChangeEventCaches)
            {
                deferredChangeEvent.Execute();
            }

            ListPool<DeferredChangeEvent>.Release(deferredChangeEventCaches);
            return significantChange;
        }

        internal bool UpdateTagMapDeferredParentRemoval_Internal(GameplayTag tag, int countDelta, List<DeferredChangeEvent> deferredChangeEvents)
        {
            if (!UpdateExplicitTags(tag, countDelta, true))
            {
                return false;
            }

            return GatherTagChangeDelegates(tag, countDelta, deferredChangeEvents);
        }

        private bool UpdateExplicitTags(GameplayTag tag, int countDelta, bool deferParentTagsOnRemove = false)
        {
            var isExist = explicityTags.HasTagExact(tag);
            if (!isExist)
            {
                if (countDelta > 0)
                {
                    explicityTags.AddTag(tag);
                }
                else
                {
                    if (explicityTags.HasTag(tag))
                    {
                        if (AbilitySystemLog.IsWarningAllowed())
                        {
                            AbilitySystemLog.Warning("Attempted to remove tag: {0} from tag count container, but it is not explicitly in the container!", tag.ToString());
                        }
                    }
                    
                    return false;
                }
            }

            explicitTagCountMap.TryGetValue(tag, out var count);
            count = Math.Max(count + countDelta, 0);
            if (count != 0)
            {
                explicitTagCountMap[tag] = count;
            }
            else
            {
                explicityTags.RemoveTag(tag, deferParentTagsOnRemove);
                explicitTagCountMap.Remove(tag);
            }
            
            return true;
        }

        [MethodImpl((MethodImplOptions)256)]
        private int GetGameplayTagCountInternal(GameplayTag tag)
        {
            gameplayTagCountMap.TryGetValue(tag, out var count);
            return count;
        }

        private bool GatherTagChangeDelegates(GameplayTag tag, int countDelta, List<DeferredChangeEvent> deferredChangeEvents)
        {
            var tags = GameplayTagContainerPool.Get();
            tag.GetGameplayTagParents(ref tags);
            var createdSignificantChange = false;
            foreach (var currTag in tags)
            {
                gameplayTagCountMap.TryGetValue(currTag, out var count);
                var newCount = Math.Max(count + countDelta, 0);
                if (newCount != 0)
                {
                    gameplayTagCountMap[currTag] = newCount;
                }
                else
                {
                    gameplayTagCountMap.Remove(currTag);
                }
                
                var significantChange = count == 0 || newCount == 0;
                createdSignificantChange |= significantChange;

                AddDeferredChangeEvents(currTag, newCount, onTagChangeEvent, deferredChangeEvents, significantChange);
                if (gameplayTagEventMap.TryGetValue(currTag, out var delegateInfo))
                {
                    AddDeferredChangeEvents(currTag, newCount, delegateInfo, deferredChangeEvents, significantChange);
                }
            }

            GameplayTagContainerPool.Release(tags);
            return createdSignificantChange;
        }

        private static void AddDeferredChangeEvents(GameplayTag tag, int count, DelegateInfo info, List<DeferredChangeEvent> deferredChangeEvents, bool significantChange)
        {
            if (info.onAnyChanged != null)
            {
                var change = new DeferredChangeEvent
                {
                    changedEvent = info.onAnyChanged,
                    tag = tag,
                    count = count
                };
                
                deferredChangeEvents.Add(change);
            }
            
            if (significantChange && info.onNewOrRemove != null)
            {
                var change = new DeferredChangeEvent
                {
                    changedEvent = info.onNewOrRemove,
                    tag = tag,
                    count = count
                };
                        
                deferredChangeEvents.Add(change);
            }
        }

        public void RegisterGameplayTagEvent(GameplayTag tag, GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            if (!gameplayTagEventMap.TryGetValue(tag, out var delegateInfo))
            {
                delegateInfo = new DelegateInfo();
            }

            if (type == GameplayTagEventType.NewOrRemoved)
            {
                delegateInfo.onNewOrRemove += onGameplayEffectTagCountChanged;
            }
            else
            {
                delegateInfo.onAnyChanged += onGameplayEffectTagCountChanged;
            }
            
            gameplayTagEventMap[tag] = delegateInfo;
        }
        
        public void UnregisterGameplayTagEvent(GameplayTag tag, GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            if (!gameplayTagEventMap.TryGetValue(tag, out var delegateInfo))
            {
                return;
            }

            if (type == GameplayTagEventType.NewOrRemoved)
            {
                delegateInfo.onNewOrRemove -= onGameplayEffectTagCountChanged;
            }
            else
            {
                delegateInfo.onAnyChanged -= onGameplayEffectTagCountChanged;
            }

            if (delegateInfo.onNewOrRemove == null && delegateInfo.onAnyChanged == null)
            {
                gameplayTagEventMap.Remove(tag);
            }
            else
            {
                gameplayTagEventMap[tag] = delegateInfo;
            }
        }

        public void RegisterGenericGameplayEvent(GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            if (type == GameplayTagEventType.NewOrRemoved)
            {
                onTagChangeEvent.onNewOrRemove += onGameplayEffectTagCountChanged;
            }
            else
            {
                onTagChangeEvent.onAnyChanged += onGameplayEffectTagCountChanged;
            }
        }

        public void UnregisterGenericGameplayEvent(GameplayTagEventType type, GameplayEffectTagCountChangedDelegate onGameplayEffectTagCountChanged)
        {
            if (type == GameplayTagEventType.NewOrRemoved)
            {
                onTagChangeEvent.onNewOrRemove -= onGameplayEffectTagCountChanged;
            }
            else
            {
                onTagChangeEvent.onAnyChanged -= onGameplayEffectTagCountChanged;
            }
        }

        public GameplayTagContainer GetExplicitGameplayTags()
        {
            return explicityTags;
        }
        
        public void GetExplicitGameplayTags(ref GameplayTagContainer tagContainer)
        {
            tagContainer.AddTags(explicityTags);
        }

        public void FillParentTags()
        {
            explicityTags.FillParentTags();
        }

        public void Reset()
        {
            gameplayTagCountMap.Clear();
            explicitTagCountMap.Clear();
            gameplayTagEventMap.Clear();
            explicityTags.Clear();
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            ToString(builder);
            return builder.ToString();
        }

        public void ToString(StringBuilder builder)
        {
            if (explicitTagCountMap.Count == 0)
            {
                builder.Append("none");
            }
            else
            {
                foreach (var kv in explicitTagCountMap)
                {
                    builder.Append(kv.Key);
                    builder.Append(':');
                    builder.Append(kv.Value);
                    builder.Append("   ");
                }
            }
        }
    }
    
    /** Rather a tag was added or removed, used in callbacks */
    public enum GameplayTagEventType
    {
        /** Event only happens when tag is new or completely removed */
        NewOrRemoved,

        /** Event happens any time tag "count" changes */
        AnyCountChange		
    }
}