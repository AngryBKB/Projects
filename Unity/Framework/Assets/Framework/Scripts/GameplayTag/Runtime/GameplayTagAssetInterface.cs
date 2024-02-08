namespace Framework.GameplayTags
{
    public interface IGameplayTagAssetInterface
    {
        /**
    	 * Get any owned gameplay tags on the asset
    	 * 
    	 * @param OutTags Set of tags on the asset
    	 */
        void GetOwnedGameplayTags(ref GameplayTagContainer tagContainer);

        GameplayTagContainer GetOwnedGameplayTags();

        /**
    	 * Check if the asset has a gameplay tag that matches against the specified tag (expands to include parents of asset tags)
    	 * 
    	 * @param tag	Tag to check for a match
    	 * 
    	 * @return True if the asset has a gameplay tag that matches, false if not
    	 */
        bool HasMatchingGameplayTag(GameplayTag tag);

        /**
    	 * Check if the asset has gameplay tags that matches against all of the specified tags (expands to include parents of asset tags)
    	 * 
    	 * @param TagContainer			Tag container to check for a match
    	 * 
    	 * @return True if the asset has matches all of the gameplay tags, will be true if container is empty
    	 */
        bool HasAllMatchingGameplayTags(GameplayTagContainer tagContainer);

        /**
    	 * Check if the asset has gameplay tags that matches against any of the specified tags (expands to include parents of asset tags)
    	 * 
    	 * @param TagContainer			Tag container to check for a match
    	 * 
    	 * @return True if the asset has matches any of the gameplay tags, will be false if container is empty
    	 */
        bool HasAnyMatchingGameplayTags(GameplayTagContainer tagContainer);
    }
}