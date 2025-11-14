using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Gameplay;
using Framework.Pool;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public class GameplayAbilityTargetData
    {
        private static readonly GameplayAbilityTargetData emptyData = new GameplayAbilityTargetData();

        public static GameplayAbilityTargetData empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyData;
            }
        }

        public virtual void ApplyGameplayEffect(GameplayEffect gameplayEffect, GameplayEffectContextHandle context, int level, int stacks = 1, List<ActiveGameplayEffectHandle> appliedHandles = null)
        {
            if (!HasActor())
            {
                return;
            }

            using var spec = ReferencePool<GameplayEffectSpec>.Get();
            spec.Initialize(gameplayEffect, context, level);
            spec.SetStackCount(stacks);

            ApplyGameplayEffectSpec(spec, appliedHandles);

            ReferencePool<GameplayEffectSpec>.Release(spec);
        }

        protected virtual void ApplyGameplayEffectSpec(GameplayEffectSpec spec, List<ActiveGameplayEffectHandle> appliedHandles = null)
        {
            var actors = GetActors();
            if (actors == null)
            {
                return;
            }
            
            foreach (var actor in actors)
            {
                var targetComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(actor);
                if (targetComponent == null)
                {
                    continue;
                }
                
                using var applySpec = ReferencePool<GameplayEffectSpec>.Get();
                var context = spec.GetContext().Duplicate();
                applySpec.CopyFrom(spec);
                applySpec.SetContext(context);
                
                AddTargetDataToContext(context);

                var handle = context.GetInstigatorAbilitySystemComponent().ApplyGameplayEffectSpecToTarget(applySpec, targetComponent);
                if (appliedHandles != null)
                {
                    appliedHandles.Add(handle);
                }
                
                ReferencePool<GameplayEffectSpec>.Release(spec);
            }
        }

        protected ActiveGameplayEffectHandle ApplyGameplayEffectSpecToTarget(Actor target, GameplayEffectSpec spec)
        {
            var targetComponent = AbilitySystemHelper.GetAbilitySystemComponentFromActor(target);
            if (targetComponent == null)
            {
                return ActiveGameplayEffectHandle.empty;
            }
                
            using var applySpec = ReferencePool<GameplayEffectSpec>.Get();
            var context = spec.GetContext().Duplicate();
            applySpec.CopyFrom(spec);
            applySpec.SetContext(context);
                
            AddTargetDataToContext(context);

            var handle = context.GetInstigatorAbilitySystemComponent().ApplyGameplayEffectSpecToTarget(applySpec, targetComponent);
            ReferencePool<GameplayEffectSpec>.Release(spec);

            return handle;
        }
        
        protected virtual void AddTargetDataToContext(GameplayEffectContextHandle context)
        {
            if (HasOrigin())
            {
                context.AddOrigin(GetOrigin());
            }
            
            if (HasEndPoint())
            {
                context.AddEndPoint(GetEndPoint());
            }

            if (HasHitResult())
            {
                context.AddHitResult(GetHitResult());
            }
        }

        public virtual bool HasOrigin()
        {
            return false;
        }

        public virtual Vector3 GetOrigin()
        {
            return Vector3.zero;
        }

        public virtual bool HasEndPoint()
        {
            return false;
        }

        public virtual Vector3 GetEndPoint()
        {
            return Vector3.zero;
        }

        public virtual bool HasHitResult()
        {
            return false;
        }

        public virtual RaycastHit GetHitResult()
        {
            return new RaycastHit();
        }

        public bool HasActor()
        {
            var actors = GetActors();
            return actors != null && actors.Count > 0;
        }
        
        public virtual List<Actor> GetActors()
        {
            return null;
        }

        public virtual Actor GetActor(int index)
        {
            var actors = GetActors();
            if (actors != null && actors.Count > index)
            {
                return actors[index];
            }

            return null;
        }
    }
    
    public struct GameplayAbilityTargetDataHandle
    {
        private List<GameplayAbilityTargetData> datas;

        public GameplayAbilityTargetDataHandle(GameplayAbilityTargetData data)
        {
            datas = new List<GameplayAbilityTargetData>(1) { data };
        }
        
        public GameplayAbilityTargetDataHandle(IEnumerable<GameplayAbilityTargetData> datas)
        {
            this.datas = new List<GameplayAbilityTargetData>(datas);
        }

        public int Num()
        {
            return datas != null ? datas.Count : 0;
        }

        public GameplayAbilityTargetData Get(int index)
        {
            return IsValid(index) ? datas[index] : GameplayAbilityTargetData.empty;
        }

        public void Add(GameplayAbilityTargetData data)
        {
            if (datas == null)
            {
                datas = new List<GameplayAbilityTargetData>(1);
            }

            datas.Add(data);
        }
        
        public void Append(GameplayAbilityTargetDataHandle other)
        {
            if (other.datas != null)
            {
                if (datas == null)
                {
                    datas = new List<GameplayAbilityTargetData>(other.datas);
                }
                else
                {
                    datas.AddRange(other.datas);
                }
            }
        }

        public bool IsValid(int index)
        {
            if (datas != null && index >= 0 && index < datas.Count)
            {
                return true;
            }
            
            return false;
        }

        public void Clear()
        {
            if (datas != null)
            {
                datas.Clear();
            }
        }
    }
}