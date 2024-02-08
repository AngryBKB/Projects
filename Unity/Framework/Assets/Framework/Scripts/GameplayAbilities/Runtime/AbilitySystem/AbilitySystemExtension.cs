using Framework.GameplayTags;

namespace Framework.GameplayAbilities
{
    public static class AbilitySystemExtension
    {
        public static void Add(ref this GameplayTagContainer? tagContainer, GameplayTag tag)
        {
            if (tag.IsValid && tagContainer.HasValue)
            {
                var value = tagContainer.Value;
                value.AddTag(tag);
                tagContainer = value;
            }
        }
    }
}