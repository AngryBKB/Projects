using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Extension;
using Framework.GameplayTags;
using Framework.Pool;

namespace Framework.GameplayAbilities
{
    public delegate void AggregatorForEachDelegate(GameplayModifierEvaluationChannel channel, GameplayModOp modOp, AggregatorMod aggregatorMod);
    
    public class Aggregator : IDisposable, IResettable
    {
        private float baseValue;
        private GameplayAttribute attribute;
        private int broadcastingDirtyCount;
        private readonly Dictionary<GameplayModifierEvaluationChannel, AggregatorModChannel> modChannelMap = new Dictionary<GameplayModifierEvaluationChannel, AggregatorModChannel>();
        private List<ActiveGameplayEffectHandle> dependentHandles;
        
        public event AggregatorDirty onDirty;
        public AggregatorCustomQualifiesFunc aggregatorCustomQualifiesFunc;

        // public Aggregator(float baseValue, GameplayAttribute attribute)
        // {
        //     this.baseValue = baseValue;
        //     this.attribute = attribute;
        // }

        public void Init(float inBaseValue, in GameplayAttribute inAttribute)
        {
            baseValue = inBaseValue;
            attribute = inAttribute;
        }
        
        public void AddAggregatorMod(float magnitude, GameplayModOp modOp, GameplayModifierEvaluationChannel channel, GameplayTagRequirements sourceTags, GameplayTagRequirements targetTags, ActiveGameplayEffectHandle handle)
        {
            var modChannel = FindOrAddModChannel(channel);
            modChannel.AddMod(magnitude, modOp, sourceTags, targetTags, handle);
            
            BroadcastOnDirty();
        }

        public void UpdateAggregatorMod(float magnitude, GameplayModOp modOp, GameplayModifierEvaluationChannel channel, GameplayTagRequirements sourceTags, GameplayTagRequirements targetTags, ActiveGameplayEffectHandle handle)
        {
            RemoveAggregatorModInternal(handle);
            AddAggregatorMod(magnitude, modOp, channel, sourceTags, targetTags, handle);
        }
        
        public void RemoveAggregatorMod(ActiveGameplayEffectHandle handle)
        {
            RemoveAggregatorModInternal(handle);
            BroadcastOnDirty();
        }

        private void RemoveAggregatorModInternal(ActiveGameplayEffectHandle handle)
        {
            if (!handle.isValid)
            {
                return;
            }
            
            foreach (var modChannel in modChannelMap.Values)
            {
                modChannel.RemoveWithHandle(handle);
            }
        }

        private AggregatorModChannel FindOrAddModChannel(GameplayModifierEvaluationChannel channel)
        {
            if (!modChannelMap.TryGetValue(channel, out var modChannel))
            {
                modChannel = AggregatorModChannel.Create();
                modChannelMap.Add(channel, modChannel);
            }

            return modChannel;
        }

        public void ExecModOnBaseValue(GameplayModOp modOp, float magnitude)
        {
            baseValue = StaticExecModOnBaseValue(baseValue, modOp, magnitude);
            BroadcastOnDirty();
        }

        public float Evaluate(in AggregatorEvaluateParameters parameters)
        {
            return EvaluateWithBaseToChannel(baseValue, in parameters, GameplayModifierEvaluationChannel.End - 1);
        }

        public float EvaluateToChannel(in AggregatorEvaluateParameters parameters, GameplayModifierEvaluationChannel finalChannel)
        {
            return EvaluateWithBaseToChannel(baseValue, parameters, finalChannel);
        }

        [MethodImpl((MethodImplOptions)256)]
        public float EvaluateWithBase(float inBaseValue, in AggregatorEvaluateParameters parameters)
        {
            return EvaluateWithBaseToChannel(inBaseValue, in parameters, GameplayModifierEvaluationChannel.End - 1);
        }

        public float EvaluateWithBaseToChannel(float inBaseValue, in AggregatorEvaluateParameters parameters, GameplayModifierEvaluationChannel finalChannel)
        {
            EvaluateQualificationForAllMods(in parameters);

            var computeValue = inBaseValue;

            for (var channel = GameplayModifierEvaluationChannel.Channel0; channel <= finalChannel; channel++)
            {
                if (modChannelMap.TryGetValue(channel, out var modChannel))
                {
                    computeValue = modChannel.EvaluateWithBase(computeValue);
                }
            }

            return computeValue;
        }

        public float EvaluateBonus(in AggregatorEvaluateParameters parameters)
        {
            return Evaluate(in parameters) - GetBaseValue();
        }

        public float EvaluateContribution(in AggregatorEvaluateParameters parameters, ActiveGameplayEffectHandle handle)
        {
            if (handle.isValid)
            {
                var handles = ListPool<ActiveGameplayEffectHandle>.Get();
                var paramsExcludingHandle = new AggregatorEvaluateParameters(parameters.sourceTags, parameters.targetTags, parameters.appliedSourceTagFilter, parameters.appliedTargetTagFilter, handles);
                paramsExcludingHandle.AddIgnoreHandel(handle);

                var value0 = Evaluate(in parameters);
                var value1 = Evaluate(in paramsExcludingHandle);

                ListPool<ActiveGameplayEffectHandle>.Release(handles);

                return value0 - value1;
            }
            
            return 0;
        }

        public void EvaluateQualificationForAllMods(in AggregatorEvaluateParameters parameters)
        {
            foreach (var modChannel in modChannelMap.Values)
            {
                modChannel.UpdateQualifiesOnAllMods(in parameters);
            }

            if (aggregatorCustomQualifiesFunc != null)
            {
                aggregatorCustomQualifiesFunc.Invoke(this);
            }
        }

        public void AddDependent(ActiveGameplayEffectHandle handle)
        {
            if (dependentHandles == null)
            {
                dependentHandles = ListPool<ActiveGameplayEffectHandle>.Get();
            }

            dependentHandles.Add(handle);
        }

        public void RemoveDependent(ActiveGameplayEffectHandle handle)
        {
            if (dependentHandles == null)
            {
                return;
            }

            dependentHandles.Remove(handle);
            if (dependentHandles.Count == 0)
            {
                ListPool<ActiveGameplayEffectHandle>.Release(dependentHandles);
                dependentHandles = null;
            }
        }

        public void BroadcastOnDirty()
        {
            if (ScopedAggregatorOnDirtyBatch.globalBatchCount > 0 && (onDirty != null || dependentHandles != null && dependentHandles.Count > 0))
            {
                ScopedAggregatorOnDirtyBatch.dirtyAggregators.Add(this);
                return;
            } 
            
            if (broadcastingDirtyCount > 10)
            {
                if (onDirty != null)
                {
                    onDirty.Invoke(this, attribute, true);
                    if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("FAggregator detected cyclic attribute dependencies. We are skipping a recursive dirty call. Its possible the resulting attribute values are not what you expect!");
                    }
                    
                    return;
                }
            }
            
            broadcastingDirtyCount += 1;
            
            if (onDirty != null)
            {
                onDirty.Invoke(this, attribute, false);
            }

            if (dependentHandles != null)
            {
                var handles = ListPool<ActiveGameplayEffectHandle>.Get();
                handles.AddRange(dependentHandles);
                dependentHandles.Clear();
                
                foreach (var handle in handles)
                {
                    if (handle.TryGetOwningAbilitySystemComponent(out var abilitySystemComponent))
                    {
                        abilitySystemComponent.OnMagnitudeDependencyChange(handle, this);
                        dependentHandles.Add(handle);
                    }
                }

                ListPool<ActiveGameplayEffectHandle>.Release(handles);
            }

            broadcastingDirtyCount -= 1;
        }

        [MethodImpl((MethodImplOptions)256)]
        public float GetBaseValue()
        {
            return baseValue;
        }

        public void SetBaseValue(float value, bool broadcastDirtyEvent = true)
        {
            baseValue = value;
            if (broadcastDirtyEvent)
            {
                BroadcastOnDirty();
            }
        }
        
        public static float StaticExecModOnBaseValue(float baseValue, GameplayModOp modOp, float magnitude)
        {
            switch (modOp)
            {
                case GameplayModOp.Add:
                    baseValue += magnitude;
                    break;
                case GameplayModOp.Multiply:
                    baseValue *= magnitude;
                    break;
                case GameplayModOp.Divide:
                    if (!AbilitySystemHelper.IsNearlyZero(magnitude))
                    {
                        baseValue /= magnitude;
                    }
                    else if (AbilitySystemLog.IsWarningAllowed())
                    {
                        AbilitySystemLog.Warning("Division summation was 0.0f.");
                    }
                    break;
                case GameplayModOp.Override:
                    baseValue = magnitude;
                    break;
                case GameplayModOp.Max:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(modOp), modOp, null);
            }
            
            return baseValue;
        }
        
        public void TakeSnapshotOf(Aggregator aggregator)
        {
            aggregator.Init(baseValue, in attribute);
            foreach (var map in modChannelMap)
            {
                var key = map.Key;
                var modChannel = AggregatorModChannel.Create();
                
                foreach (var modMap in map.Value.modMap)
                {
                    if (modMap.Value.Count == 0)
                    {
                        continue;
                    }
                    
                    var mods = ListPool<AggregatorMod>.Get(); //new List<AggregatorMod>(modMap.Value.Count);
                    for (var i = 0; i < mods.Count; i++)
                    {
                        var other = mods[i];
                        var mod = ReferencePool<AggregatorMod>.Get(); //new AggregatorMod(modMap.Value[i]);
                        mod.magnitude = other.magnitude;
                        mod.handle = other.handle;
                        mod.sourceTagReqs = other.sourceTagReqs;
                        mod.targetTagReqs = other.targetTagReqs;
                        
                        mods.Add(mod);
                    }
                    
                    modChannel.modMap.Add(modMap.Key, mods);
                }
                
                aggregator.modChannelMap.Add(key, modChannel);
            }
        }

        public Aggregator TakeSnapshotOf()
        {
            var aggregator = ReferencePool<Aggregator>.Get(); //new Aggregator(baseValue, attribute);
            TakeSnapshotOf(aggregator);
            return aggregator;
        }

        public void GetAllAggregatorMods(ref Dictionary<GameplayModifierEvaluationChannel, Dictionary<GameplayModOp, List<AggregatorMod>>> outModMap)
        {
            foreach (var kv in modChannelMap)
            {
                outModMap.Add(kv.Key, kv.Value.modMap);
            }
        }
        
        public void ForEachAttributeMod(AggregatorForEachDelegate action)
        {
            foreach (var kv in modChannelMap)
            {
                foreach (var kv2 in kv.Value.modMap)
                {
                    foreach (var mod in kv2.Value)
                    {
                        action(kv.Key, kv2.Key, mod);
                    }
                }
            }
        }

        public void ForEachQualifiedAttributeMod(AggregatorForEachDelegate action)
        {
            foreach (var kv in modChannelMap)
            {
                foreach (var kv2 in kv.Value.modMap)
                {
                    foreach (var mod in kv2.Value)
                    {
                        if (mod.Qualifies())
                        {
                            action(kv.Key, kv2.Key, mod);
                        }
                    }
                }
            }
        }

        public void Reset()
        {
            foreach (var modChannel in modChannelMap.Values)
            {
                modChannel.Dispose();
            }
            
            modChannelMap.Clear();
            if (dependentHandles != null)
            {
                ListPool<ActiveGameplayEffectHandle>.Release(dependentHandles);
                dependentHandles = null;
            }

            baseValue = 0;
            attribute = GameplayAttribute.empty;
            broadcastingDirtyCount = 0;
            onDirty = null;
            aggregatorCustomQualifiesFunc = null;
        }
        
        public void Dispose()
        {
            Reset();
        }
    }

    public struct AggregatorModChannel
    {
        internal Dictionary<GameplayModOp, List<AggregatorMod>> modMap;

        public static AggregatorModChannel Create()
        {
            var modChannel = new AggregatorModChannel();
            var modMap = CachePool.Get<Dictionary<GameplayModOp, List<AggregatorMod>>>(nameof(AggregatorModChannel));
            if (modMap == null)
            {
                modMap = new Dictionary<GameplayModOp, List<AggregatorMod>>((int)GameplayModOp.Max);
            }

            modChannel.modMap = modMap;
            return modChannel;
        }

        public void AddMod(float magnitude, GameplayModOp modOp, GameplayTagRequirements sourceTagReqs, GameplayTagRequirements targetTagReqs, ActiveGameplayEffectHandle handle)
        {
            var mods = FindOrCreateMods(modOp);

            var mod = ReferencePool<AggregatorMod>.Get();
            mod.magnitude = magnitude;
            mod.handle = handle;
            mod.sourceTagReqs = sourceTagReqs;
            mod.targetTagReqs = targetTagReqs;

            mods.Add(mod);
        }

        public void RemoveWithHandle(ActiveGameplayEffectHandle handle)
        {
            foreach (var mods in modMap.Values)
            {
                for (var i = mods.Count - 1; i >= 0; i--)
                {
                    var mod = mods[i];
                    if (mod.handle == handle)
                    {
                        mods.RemoveAtSwap(i);
                        ReferencePool<AggregatorMod>.Release(mod);
                    }
                }
            }
        }

        private List<AggregatorMod> FindOrCreateMods(GameplayModOp modOp)
        {
            if (!modMap.TryGetValue(modOp, out var mods))
            {
                mods = ListPool<AggregatorMod>.Get(); //new List<AggregatorMod>();
                modMap.Add(modOp, mods);
            }

            return mods;
        }

        public void UpdateQualifiesOnAllMods(in AggregatorEvaluateParameters parameters)
        {
            foreach (var mods in modMap.Values)
            {
                foreach (var mod in mods)
                {
                    mod.UpdateQualifies(in parameters);
                }
            }
        }

        public float EvaluateWithBase(float baseValue)
        {
            if (modMap.TryGetValue(GameplayModOp.Override, out var mods))
            {
                foreach (var mod in mods)
                {
                    if (mod.Qualifies())
                    {
                        return mod.magnitude;
                    }
                }
            }

            modMap.TryGetValue(GameplayModOp.Add, out mods);
            var additive = SumMod(mods, GameplayEffectUtilities.GetModifierBiasByModifierOp(GameplayModOp.Add));
            
            modMap.TryGetValue(GameplayModOp.Multiply, out mods);
            var multiplicitive = SumMod(mods, GameplayEffectUtilities.GetModifierBiasByModifierOp(GameplayModOp.Multiply));
           
            modMap.TryGetValue(GameplayModOp.Divide, out mods);
            var division = SumMod(mods, GameplayEffectUtilities.GetModifierBiasByModifierOp(GameplayModOp.Divide));

            if (AbilitySystemHelper.IsNearlyZero(division))
            {
                if (AbilitySystemLog.IsWarningAllowed())
                {
                    AbilitySystemLog.Warning("Division summation was 0.0f in AggregatorModChannel.");
                }
                
                division = 1;
            }

            return (baseValue + additive) * multiplicitive / division;
        }

        private static float SumMod(List<AggregatorMod> mods, float bias)
        {
            var sum = bias;
            if (mods != null)
            {
                foreach (var mod in mods)
                {
                    if (mod.Qualifies())
                    {
                        sum += mod.magnitude - bias;
                    }
                }   
            }

            return sum;
        }

        public void Dispose()
        {
            foreach (var mods in modMap.Values)
            {
                foreach (var mod in mods)
                {
                    ReferencePool<AggregatorMod>.Release(mod);
                }

                ListPool<AggregatorMod>.Release(mods);
            }

            modMap.Clear();
            CachePool.Cache(nameof(AggregatorModChannel), modMap);
            modMap = null;
        }
    }

    public class AggregatorMod : IDisposable, IResettable
    {
        public float magnitude;
        public ActiveGameplayEffectHandle handle;
        public GameplayTagRequirements sourceTagReqs;
        public GameplayTagRequirements targetTagReqs;

        private bool isQualified;
        
        [MethodImpl((MethodImplOptions)256)]
        public bool Qualifies()
        {
            return isQualified;
        }

        public void UpdateQualifies(in AggregatorEvaluateParameters parameters)
        {
            isQualified = false;
            if (handle.isValid && parameters.ignoreHandles != null)
            {
                foreach (var h in parameters.ignoreHandles)
                {
                    if (handle == h)
                    {
                        return;
                    }
                }
            }
            
            var sourceMet = sourceTagReqs.IsEmpty() || sourceTagReqs.RequirementsMet(parameters.sourceTags);
            if (!sourceMet)
            {
                return;
            }
            
            var targetMet = targetTagReqs.IsEmpty() || targetTagReqs.RequirementsMet(parameters.targetTags);
            if (!targetMet)
            {
                return;
            }

            if (handle.TryGetOwningAbilitySystemComponent(out var abilitySystemComponent))
            {
                if (!parameters.appliedSourceTagFilter.IsEmpty)
                {
                    var tags = abilitySystemComponent.GetActiveGameplayEffectSourceTagsFromHandle(handle);
                    if (tags.HasAll(parameters.appliedSourceTagFilter))
                    {
                        return;
                    }
                }

                if (!parameters.appliedTargetTagFilter.IsEmpty)
                {
                    var tags = abilitySystemComponent.GetActiveGameplayEffectTargetTagsFromHandle(handle);
                    if (tags.HasAll(parameters.appliedTargetTagFilter))
                    {
                        return;
                    }
                }
            }

            isQualified = true;
        }

        public void Reset()
        {
            magnitude = 0;
            handle = ActiveGameplayEffectHandle.empty;
            sourceTagReqs = GameplayTagRequirements.empty;
            targetTagReqs = GameplayTagRequirements.empty;
            isQualified = false;
        }
        
        public void Dispose()
        {
            Reset();
        }
    }

    public readonly struct AggregatorEvaluateParameters
    {
        public readonly GameplayTagContainer sourceTags;
        public readonly GameplayTagContainer targetTags;
        public readonly GameplayTagContainer appliedSourceTagFilter;
        public readonly GameplayTagContainer appliedTargetTagFilter;
        public readonly List<ActiveGameplayEffectHandle> ignoreHandles;

        private static readonly AggregatorEvaluateParameters emptyParameters = new AggregatorEvaluateParameters();

        public static AggregatorEvaluateParameters empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyParameters;
            }
        }
        
        public AggregatorEvaluateParameters(GameplayTagContainer sourceTags, GameplayTagContainer targetTags)
        {
            this.sourceTags = sourceTags;
            this.targetTags = targetTags;
            appliedSourceTagFilter = GameplayTagContainer.Empty;
            appliedTargetTagFilter = GameplayTagContainer.Empty;
            ignoreHandles = null;
        }

        public AggregatorEvaluateParameters(GameplayTagContainer sourceTags, GameplayTagContainer targetTags, GameplayTagContainer appliedSourceTagFilter, GameplayTagContainer appliedTargetTagFilter, List<ActiveGameplayEffectHandle> ignoreHandles = null)
        {
            this.sourceTags = sourceTags;
            this.targetTags = targetTags;
            this.appliedSourceTagFilter = appliedSourceTagFilter;
            this.appliedTargetTagFilter = appliedTargetTagFilter;
            this.ignoreHandles = ignoreHandles;
        }
        
        public AggregatorEvaluateParameters(in AggregatorEvaluateParameters other)
        {
            sourceTags = other.sourceTags;
            targetTags = other.targetTags;
            appliedSourceTagFilter = other.appliedSourceTagFilter;
            appliedTargetTagFilter = other.appliedTargetTagFilter;

            if (other.ignoreHandles != null && other.ignoreHandles.Count > 0)
            {
                ignoreHandles = new List<ActiveGameplayEffectHandle>(other.ignoreHandles);
            }
            else
            {
                ignoreHandles = null;
            }
        }

        public void AddIgnoreHandel(ActiveGameplayEffectHandle handle)
        {
            if (ignoreHandles == null)
            {
                return;
            }

            ignoreHandles.Add(handle);
        }
    }

    public struct ScopedAggregatorOnDirtyBatch : IDisposable
    {
        public static int globalBatchCount;
        public static readonly HashSet<Aggregator> dirtyAggregators = new HashSet<Aggregator>();

        public static ScopedAggregatorOnDirtyBatch Lock()
        {
            globalBatchCount += 1;
            return new ScopedAggregatorOnDirtyBatch();
        }
        
        public void Dispose()
        {
            globalBatchCount -= 1;
            if (globalBatchCount == 0 && dirtyAggregators.Count > 0)
            {
                var aggregators = ListPool<Aggregator>.Get();
                
                aggregators.AddRange(dirtyAggregators);
                dirtyAggregators.Clear();

                foreach (var aggregator in aggregators)
                {
                    aggregator.BroadcastOnDirty();
                }

                ListPool<Aggregator>.Release(aggregators);
            }
        }
    }
}