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

            if (customMatchDelegate != null)
            {
                if (!customMatchDelegate(spec))
                {
                    return false;
                }
            }

            if (!owningTagQuery.IsEmpty)
            {
                using var tags = GameplayTagContainerPool.Get();
                tags.AddTags(spec.gameplayEffect.gameplayEffectTags);
                tags.AddTags(spec.dynamicAssetTags);
                tags.AddTags(spec.gameplayEffect.ownedTagsContainer);
                tags.AddTags(spec.dynamicGrantedTags);

                if (!owningTagQuery.Matches(tags))
                {
                    return false;
                }
            }

            if (!effectTagQuery.IsEmpty)
            {
                using var tags = GameplayTagContainerPool.Get();
                tags.AddTags(spec.gameplayEffect.gameplayEffectTags);
                tags.AddTags(spec.dynamicAssetTags);
                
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
            return owningTagQuery.IsEmpty && effectTagQuery.IsEmpty && sourceTagQuery.IsEmpty && customMatch == null;
        }

        /** Creates an effect query that will match if there are any common tags between the given tags and an ActiveGameplayEffect's owning tags */
        public static GameplayEffectQuery MakeQuery_MatchAnyOwningTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { owningTagQuery = GameplayTagQuery.MakeQuery_MatchAnyTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if all of the given tags are in the ActiveGameplayEffect's owning tags */
        public static GameplayEffectQuery MakeQuery_MatchAllOwningTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { owningTagQuery = GameplayTagQuery.MakeQuery_MatchAllTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if there are no common tags between the given tags and an ActiveGameplayEffect's owning tags */
        public static GameplayEffectQuery MakeQuery_MatchNoOwningTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { owningTagQuery = GameplayTagQuery.MakeQuery_MatchNoTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if there are any common tags between the given tags and an ActiveGameplayEffect's tags */
        public static GameplayEffectQuery MakeQuery_MatchAnyEffectTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { effectTagQuery = GameplayTagQuery.MakeQuery_MatchAnyTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if all of the given tags are in the ActiveGameplayEffect's tags */
        public static GameplayEffectQuery MakeQuery_MatchAllEffectTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { effectTagQuery = GameplayTagQuery.MakeQuery_MatchAllTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if there are no common tags between the given tags and an ActiveGameplayEffect's tags */
        public static GameplayEffectQuery MakeQuery_MatchNoEffectTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { effectTagQuery = GameplayTagQuery.MakeQuery_MatchNoTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if there are any common tags between the given tags and an ActiveGameplayEffect's source spec tags */
        public static GameplayEffectQuery MakeQuery_MatchAnySourceSpecTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { sourceTagQuery = GameplayTagQuery.MakeQuery_MatchAnyTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if all of the given tags are in the ActiveGameplayEffect's source spec tags */
        public static GameplayEffectQuery MakeQuery_MatchAllSourceSpecTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { sourceTagQuery = GameplayTagQuery.MakeQuery_MatchAllTags(tags) };

            return query;
        }

        /** Creates an effect query that will match if there are no common tags between the given tags and an ActiveGameplayEffect's source spec tags */
        public static GameplayEffectQuery MakeQuery_MatchNoSourceSpecTags(GameplayTagContainer tags)
        {
            var query = new GameplayEffectQuery { sourceTagQuery = GameplayTagQuery.MakeQuery_MatchNoTags(tags) };

            return query;
        }
    }
}