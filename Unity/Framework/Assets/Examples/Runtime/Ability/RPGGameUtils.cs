using Framework.GameplayAbilities;
using Framework.GameplayTags;
using Framework.Logger;

namespace Examples
{
    public static class RPGGameUtils
    {
        public static GameplayTag FindDamageTag(GameplayEffectSpec abilitySpec)
        {
            var tags = abilitySpec.dynamicAssetTags;
            if (FindDamageTag(tags, out var damageTag))
            {
                return damageTag;
            }

            tags = abilitySpec.GetGameplayEffectTags();
            if (FindDamageTag(tags, out damageTag))
            {
                return damageTag;
            }
            
            return GameplayTag.Empty;
        }

        private static bool FindDamageTag(GameplayTagContainer tags, out GameplayTag damageTag)
        {
            if (!tags.IsEmpty)
            {
                using var damageTags = GameplayTagContainerPool.Get();

                var tempTags = damageTags;
                tags.Filter(RPGGameplayTags.Damage, ref tempTags);

                if (!damageTags.IsEmpty)
                {
                    if (damageTags.Count > 1)
                    {
                        Log.WarningFormat("Multiple damage tags found in ability spec. {0}", damageTags.ToString());
                    }
                    
                    damageTag = damageTags.First;
                    return true;
                }
            }

            damageTag = GameplayTag.Empty;
            return false;
        }
    }
}