using System.Collections.Generic;
using Framework.Gameplay;
using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public static class RPGGameUtils
    {
        public static GameplayTag FindDamageTag(GameplayEffectSpec spec)
        {
            return FindTargetTag(spec, RPGGameplayTags.Damage);
        }

        public static GameplayTag FindShieldTag(GameplayEffectSpec spec)
        {
            return FindTargetTag(spec, RPGGameplayTags.Effect_Shield);
        }
        
        private static GameplayTag FindTargetTag(GameplayEffectSpec spec, GameplayTag targetTag)
        {
            var tags = spec.dynamicAssetTags;
            if (FindTargetTag(tags, targetTag, out var damageTag))
            {
                return damageTag;
            }

            tags = spec.GetGameplayEffectTags();
            if (FindTargetTag(tags, targetTag, out damageTag))
            {
                return damageTag;
            }
            
            return GameplayTag.Empty;
        }

        private static bool FindTargetTag(GameplayTagContainer tagContainer, GameplayTag targetTag, out GameplayTag resultTag)
        {
            if (!tagContainer.IsEmpty)
            {
                using var tags = GameplayTagContainerPool.Get();

                var tempTags = tags;
                tagContainer.Filter(targetTag, ref tempTags);

                if (!tags.IsEmpty)
                {
                    if (tags.Count > 1)
                    {
                        Log.WarningFormat("Multiple target tags found. {0}", tags.ToString());
                    }
                    
                    resultTag = tags.First;
                    return true;
                }
            }

            resultTag = GameplayTag.Empty;
            return false;
        }

        public static void FilterTeamAttitude(Actor self, List<Actor> others, TeamAttitude attitude, List<Actor> results)
        {
            foreach (var other in others)
            {
                if (GenericTeamUtils.GetTeamAttitudeTowards(self, other) == attitude)
                {
                    results.Add(other);
                }
            }
        }

        private static readonly Collider[] result = new Collider[32];
        public static void FindUnitsInRadius(Vector3 position, float radius, List<RPGUnit> units)
        {
            var count = Physics.OverlapSphereNonAlloc(position, radius, result, RPGUnit.Mask);
            for (var i = 0; i < count; i++)
            {
                var collider = result[i];
                if (collider.gameObject.TryGetComponent(out RPGUnit unit))
                {
                    units.Add(unit);
                }
            }
        }
        
        public static void FindUnitsInRadius(uint team, Vector3 position, float radius, RPGUnitTeam targetTeam, RPGUnitType targetType, List<RPGUnit> units)
        {
            FindUnitsInRadius(position, radius, units);
            for (var i = units.Count - 1; i >= 0; i--)
            {
                var unit = units[i];
                if ((unit.GetUnitType() & targetType) == 0)
                {
                    units.RemoveAt(i);
                    continue;
                }
                
                var attitude = GenericTeamUtils.GetTeamAttitudeTowards(team, unit);
                if ((ToUnitTeam(attitude) & targetTeam) == 0)
                {
                    units.RemoveAt(i);
                }
            }
        }
        
        public static RPGUnitTeam ToUnitTeam(TeamAttitude attitude)
        {
            switch (attitude)
            {
                case TeamAttitude.Friendly: 
                    return RPGUnitTeam.Friendly;
                case TeamAttitude.Neutral:
                    return RPGUnitTeam.Neutral;
                case TeamAttitude.Hostile:
                    return RPGUnitTeam.Enemy;
                default:
                    return RPGUnitTeam.None;
            }
        }
    }
}