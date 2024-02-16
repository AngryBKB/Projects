using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.GameplayTags;
using UnityEngine;

namespace Framework.GameplayAbilities
{
    public abstract class ActiveGameplayEffectQueryCustomMatch : ScriptableObject
    {
        public virtual bool Match(GameplayEffectSpec spec)
        {
            return false;
        }
    }
    
    [Serializable]
    public struct GameplayEffectQuery
    {
        /** exposed delegate for providing custom matching conditions. */
        public ActiveGameplayEffectQueryCustomMatch customMatch;

        /** Native delegate for providing custom matching conditions. */
        [NonSerialized]
        public ActiveGameplayEffectQueryCustomMatchDelegate customMatchDelegate;
        
        /** Query that is matched against tags this GE gives */
        public GameplayTagQuery owningTagQuery;

        /** Query that is matched against tags this GE has */
        public GameplayTagQuery effectTagQuery;

        /** Query that is matched against tags the source of this GE has */
        public GameplayTagQuery sourceTagQuery;

        private List<ActiveGameplayEffectHandle> ignoreHandles;

        private static readonly GameplayEffectQuery emptyQuery = new GameplayEffectQuery();

        public static GameplayEffectQuery empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyQuery;
            }
        }

        public bool Match(ActiveGameplayEffect activeEffect)
        {
            if (ignoreHandles != null && ignoreHandles.Contains(activeEffect.handle))
            {
                return false;
            }
            
            return Match(activeEffect.spec);
        }

        public bool Match(GameplayEffectSpec spec)
        {
            if (spec.gameplayEffect == null)
            {
                return false;
            }

            if (customMatch != null)
            {
                if (!customMatch.Match(spec))
                {
                    return false;
                }
            }

            if (!owningTagQuery.IsEmpty)
            {
                using var tags = GameplayTagContainerPool.Get();
                if (!spec.gameplayEffect.gameplayEffectTags.IsEmpty)
                {
                    tags.AddTags(spec.gameplayEffect.gameplayEffectTags);
                }

                if (!spec.gameplayEffect.ownedTagsContainer.IsEmpty)
                {
                    tags.AddTags(spec.gameplayEffect.ownedTagsContainer);
                }

                if (!spec.dynamicGrantedTags.IsEmpty)
                {
                    tags.AddTags(spec.dynamicGrantedTags);
                }

                if (!owningTagQuery.Matches(tags))
                {
                    return false;
                }
            }

            if (!effectTagQuery.IsEmpty)
            {
                using var tags = GameplayTagContainerPool.Get();
                if (!spec.gameplayEffect.gameplayEffectTags.IsEmpty)
                {
                    tags.AddTags(spec.gameplayEffect.gameplayEffectTags);
                }

                if (!spec.dynamicAssetTags.IsEmpty)
                {
                    tags.AddTags(spec.dynamicAssetTags);
                }
                
                if (!effectTagQuery.Matches(tags))
                {
                    return false;
                }
            }

            if (!sourceTagQuery.IsEmpty)
            {
                var tags = spec.capturedSourceTags.GetSpecTags();
                if (!sourceTagQuery.Matches(tags))
                {
                    return false;
                }
            }

            return true;
        }

        public void AddIgnore(ActiveGameplayEffectHandle handle)
        {
            if (ignoreHandles == null)
            {
                ignoreHandles = new List<ActiveGameplayEffectHandle>();
            }

            ignoreHandles.Add(handle);
        }
        
        public bool IsEmpty()
        {
            return customMatch == null && owningTagQuery.IsEmpty && effectTagQuery.IsEmpty && sourceTagQuery.IsEmpty;
        }
    }
}