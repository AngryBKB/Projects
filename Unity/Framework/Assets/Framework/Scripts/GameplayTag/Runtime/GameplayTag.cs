using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Framework.GameplayTags
{
    [Serializable]
    public struct GameplayTag : IEquatable<GameplayTag>
    {
        [SerializeField]
        private string tagName;

        private static readonly GameplayTag emptyTag = new GameplayTag();

        public static GameplayTag Empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return emptyTag; }
        }

        public GameplayTag(string tagName)
        {
            if (string.IsNullOrEmpty(tagName))
            {
                throw new Exception("tagName cant be null!");
            }

            this.tagName = tagName;
        }

        public readonly string TagName
        {
            [MethodImpl((MethodImplOptions)256)]
            get { return tagName; }
        }

        public readonly bool IsValid
        {
            [MethodImpl((MethodImplOptions) 256)]
            get
            {
                return !string.IsNullOrEmpty(tagName);
            }
        }

        public readonly bool CheckIsValid
        {
            [MethodImpl((MethodImplOptions) 256)]
            get
            {
                return GameplayTagsManager.Instance.CheckIsValid(this);
            }
        }

        public readonly GameplayTag Root
        {
            get
            {
                var root = this;
                
                var node = GameplayTagsManager.Instance.GetGameplayTagNode(root);
                while (node != null)
                {
                    root = node.tag;
                    node = node.parent;
                }

                return root;
            }
        }

        public readonly bool IsRoot
        {
            get
            {
                var node = GameplayTagsManager.Instance.GetGameplayTagNode(this);
                return node != null && node.parent == null;
            }
        }

        public readonly void GetGameplayTagParents(ref GameplayTagContainer tags)
        {
            var node = GameplayTagsManager.Instance.GetGameplayTagNode(this);
            if (node != null)
            {
                //return GameplayTagContainer.CreateFromArray(node.singleContainer.ParentTags);
                tags.CopyFrom(node.singleContainer.parentTags);
            }
            else
            {
                tags = GameplayTagContainer.Empty;
            }
        }

        public readonly void GetGameplayTagChilds(ref GameplayTagContainer tags, bool recurve = true)
        {
            var node = GameplayTagsManager.Instance.GetGameplayTagNode(this);
            if (node != null)
            {
                tags.AddTag(node.tag);
                GameplayTagsManager.Instance.AddChildrenTags(ref tags, node, recurve);
            }
            else
            {
                tags = GameplayTagContainer.Empty;
            }
        }

        public readonly GameplayTag RequestDirectParent()
        {
            var node = GameplayTagsManager.Instance.GetGameplayTagNode(this);
            if (node != null && node.parent != null)
            {
                return node.parent.tag;
            }
            
            return emptyTag;
        }
        
        [MethodImpl((MethodImplOptions)256)]
        public static GameplayTag RequestGameplayTag(string tagName, bool errorIfNotFound = true)
        {
            return GameplayTagsManager.Instance.RequestGameplayTag(tagName, errorIfNotFound);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool TryRequestGameplayTag(string tagName, out GameplayTag tag, bool errorIfNotFound = true)
        {
            return GameplayTagsManager.Instance.TryRequestGameplayTag(tagName, out tag, errorIfNotFound);
        }

        /// <summary>
        /// <para>Determine if this tag matches TagToCheck, expanding our parent tags</para>
        /// <para>"A.1".MatchesTag("A") will return True, "A".MatchesTag("A.1") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="tagToCheck"></param>
        /// <returns>True if this tag matches TagToCheck</returns>
        [MethodImpl((MethodImplOptions)256)]
        public readonly bool MatchesTag(in GameplayTag tagToCheck)
        {
            if (!tagToCheck.IsValid)
            {
                return false;
            }

            var container = GameplayTagsManager.Instance.GetSingleTagContainer(this);
            return container.HasTag(tagToCheck);
        }

        /// <summary>
        /// <para>Determine if TagToCheck is valid and exactly matches this tag</para>
        /// <para>"A.1".MatchesTagExact("A") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="tagToCheck"></param>
        /// <returns>True if TagToCheck is Valid and is exactly this tag</returns>
        [MethodImpl((MethodImplOptions)256)]
        public readonly bool MatchesTagExact(in GameplayTag tagToCheck)
        {
            // Only check check explicit tag list
            return tagToCheck.IsValid && Equals(tagToCheck);
        }

        /// <summary>
        /// <para>Check to see how closely two GameplayTags match. Higher values indicate more matching terms in the tags.</para>
        /// <para></para>
        /// </summary>
        /// <param name="tag">Tag to match against</param>
        /// <returns>The depth of the match, higher means they are closer to an exact match</returns>
        [MethodImpl((MethodImplOptions)256)]
        public readonly int MatchesTagDepth(in GameplayTag tag)
        {
            return GameplayTagsManager.Instance.GameplayTagsMatchDepth(this, tag);
        }

        /// <summary>
        /// <para>Checks if this tag matches ANY of the tags in the specified container, also checks against our parent tags</para>
        /// <para>"A.1".MatchesAny({"A","B"}) will return True, "A".MatchesAny({"A.1","B"}) will return False</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return False</para>
        /// </summary>
        /// <param name="containerToCheck"></param>
        /// <returns>True if this tag matches ANY of the tags of in ContainerToCheck</returns>
        [MethodImpl((MethodImplOptions)256)]
        public readonly bool MatchesAny(in GameplayTagContainer containerToCheck)
        {
            var container = GameplayTagsManager.Instance.GetSingleTagContainer(this);
            return container.HasAny(containerToCheck);
        }

        /// <summary>
        /// <para>Checks if this tag matches ANY of the tags in the specified container, only allowing exact matches</para>
        /// <para>"A.1".MatchesAnyExact({"A","B"}) will return False</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return False</para>
        /// </summary>
        /// <param name="containerToCheck"></param>
        /// <returns>True if this tag matches ANY of the tags of in ContainerToCheck exactly</returns>
        [MethodImpl((MethodImplOptions)256)]
        public readonly bool MatchesAnyExact(in GameplayTagContainer containerToCheck)
        {
            return containerToCheck.HasTagExact(this);
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly bool Equals(GameplayTag other)
        {
            return string.Equals(tagName, other.tagName, StringComparison.CurrentCulture);
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly override bool Equals(object obj)
        {
            return obj is GameplayTag tag && Equals(tag);
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly override int GetHashCode()
        {
            return tagName == null ? 0 : tagName.GetHashCode();
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayTag left, GameplayTag right)
        {
            return string.Equals(left.tagName, right.tagName, StringComparison.CurrentCulture);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayTag left, GameplayTag right)
        {
            return !(left == right);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static int Compare(GameplayTag left, GameplayTag right)
        {
            return string.Compare(left.tagName, right.tagName, StringComparison.CurrentCulture);
        }

        [MethodImpl((MethodImplOptions)256)]
        public readonly override string ToString()
        {
            return tagName;
        }
        
        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<GameplayTag>
        {
            public bool Equals(GameplayTag x, GameplayTag y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(GameplayTag gameplayTag)
            {
                return gameplayTag.GetHashCode();
            }
        }
    }
}
