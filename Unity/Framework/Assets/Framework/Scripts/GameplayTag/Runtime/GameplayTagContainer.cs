using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

namespace Framework.GameplayTags
{
    [Serializable]
    public struct GameplayTagContainer : IEquatable<GameplayTagContainer>, IEnumerable<GameplayTag>, IDisposable
    {
        [SerializeField]
        private bool isOrdered;

        [SerializeField]
        private List<GameplayTag> gameplayTags;
        
        internal List<GameplayTag> GameplayTags
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                if (gameplayTags == null)
                {
                    gameplayTags = new List<GameplayTag>();
                }

                return gameplayTags;
            }
        }

        [SerializeField]
        internal List<GameplayTag> parentTags;

        internal List<GameplayTag> ParentTags
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                if (parentTags == null)
                {
                    parentTags = new List<GameplayTag>();
                }

                return parentTags;
            }
        }

        private static readonly GameplayTagContainer emptyTagContainer = new GameplayTagContainer();

        public static GameplayTagContainer Empty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return emptyTagContainer;
            }
        }

        public readonly int Count
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                if (gameplayTags == null)
                {
                    return 0;
                }
                
                return gameplayTags.Count;
            }
        }

        public readonly bool IsEmpty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return gameplayTags == null || gameplayTags.Count == 0;
            }
        }

        public static GameplayTagContainer CreateForPool(int capacity)
        {
            var container = new GameplayTagContainer();
            container.gameplayTags = new List<GameplayTag>(capacity);
            container.parentTags = new List<GameplayTag>(capacity);
            return container;
        }

        public GameplayTagContainer(GameplayTag tag)
        {
            parentTags = null;

            if (tag.IsValid)
            {
                gameplayTags = new List<GameplayTag>(1) {tag};
                isOrdered = false;

                AddParentsForTag(tag);
            }
            else
            {
                gameplayTags = null;
                isOrdered = true;
            }
        }

        public GameplayTagContainer(GameplayTagContainer other)
        {
            if (other.Count > 0)
            {
                gameplayTags = new List<GameplayTag>(other.GameplayTags);
            }
            else
            {
                gameplayTags = null;
            }

            if (other.parentTags != null && other.parentTags.Count > 0)
            {
                parentTags = new List<GameplayTag>(other.parentTags);
            }
            else
            {
                parentTags = null;
            }
            
            isOrdered = other.isOrdered;
        }

        public static GameplayTagContainer CreateFromArray(List<GameplayTag> tags)
        {
            var container = new GameplayTagContainer();
            if (tags != null && tags.Count > 0)
            {
                container.gameplayTags = new List<GameplayTag>(tags);
                container.FillParentTags();
            }

            return container;
        }

        public static GameplayTagContainer CreateFromArray(GameplayTag tag, List<GameplayTag> parents)
        {
            var container = new GameplayTagContainer();
            if (tag.IsValid)
            {
                container.gameplayTags = new List<GameplayTag>(1) { tag };
            }

            if (parents != null && parents.Count > 0)
            {
                container.parentTags = new List<GameplayTag>(parents);
            }

            return container;
        }

        public static GameplayTagContainer CreateFromArray(List<GameplayTag> tags, List<GameplayTag> parents)
        {
            var container = new GameplayTagContainer();
            if (tags != null && tags.Count > 0)
            {
                container.gameplayTags = new List<GameplayTag>(tags);
            }

            if (parents != null && parents.Count > 0)
            {
                container.parentTags = new List<GameplayTag>(parents);
            }

            return container;
        }

        public void CopyFrom(GameplayTagContainer other)
        {
            if (other.Count > 0)
            {
                if (gameplayTags == null)
                {
                    gameplayTags = new List<GameplayTag>(other.gameplayTags);
                }
                else
                {
                    gameplayTags.Clear();
                    gameplayTags.AddRange(other.gameplayTags);
                }
            }
            else if (gameplayTags != null)
            {
                gameplayTags.Clear();
            }

            if (other.parentTags != null && other.parentTags.Count > 0)
            {
                if (parentTags == null)
                {
                    parentTags = new List<GameplayTag>(other.parentTags);
                }
                else
                {
                    parentTags.Clear();
                    parentTags.AddRange(other.parentTags);
                }

            }
            else if (parentTags != null)
            {
                parentTags.Clear();
            }
            
            isOrdered = other.isOrdered;
        }

        public void CopyFrom(List<GameplayTag> tags)
        {
            if (tags != null && tags.Count > 0)
            {
                if (gameplayTags == null)
                {
                    gameplayTags = new List<GameplayTag>(tags);
                }
                else
                {
                    gameplayTags.Clear();
                    gameplayTags.AddRange(tags);
                }
            }
            else if (gameplayTags != null)
            {
                gameplayTags.Clear();
            }

            FillParentTags();
            isOrdered = false;
        }

        public readonly GameplayTag First
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                if (gameplayTags != null && gameplayTags.Count > 0)
                {
                    return gameplayTags[0];
                }
                
                return GameplayTag.Empty;
            }
        }

        public void Clear()
        {
            if (gameplayTags != null)
            {
                gameplayTags.Clear();
            }

            if (parentTags != null)
            {
                parentTags.Clear();
            }
            
            isOrdered = true;
        }

        public void AddTag(GameplayTag tag)
        {
            if (tag.IsValid && GameplayTags.AddUnique(tag))
            {
                AddParentsForTag(tag);
                isOrdered = false;
            }
        }
        
        public void AddTag(GameplayTag tag, bool deferParentTags)
        {
            if (tag.IsValid && GameplayTags.AddUnique(tag))
            {
                if (!deferParentTags)
                {
                    AddParentsForTag(tag);
                }
                
                isOrdered = false;
            }
        }

        public void AddTagFast(GameplayTag tag)
        {
            GameplayTags.Add(tag);
            AddParentsForTag(tag);
        }

        public void AddTags(GameplayTagContainer other)
        {
            if (other.IsEmpty)
            {
                return;
            }

            if (IsEmpty)
            {
                GameplayTags.AddRange(other.gameplayTags);
            }
            else
            {
                foreach (var tag in other.gameplayTags)
                {
                    GameplayTags.AddUnique(tag);
                }
            }

            if (other.parentTags != null && other.parentTags.Count > 0)
            {
                if (ParentTags.Count == 0)
                {
                    ParentTags.AddRange(other.parentTags);
                }
                else
                {
                    foreach (var tag in other.parentTags)
                    {
                        ParentTags.AddUnique(tag);
                    }    
                }
            }

            isOrdered = false;
        }

        public void RemoveTag(GameplayTag tag)
        {
            if (!IsEmpty && gameplayTags.Remove(tag))
            {
                FillParentTags();
            }
        }

        public void RemoveTag(GameplayTag tag, bool deferParentTags)
        {
            if (!IsEmpty && gameplayTags.Remove(tag) && !deferParentTags)
            {
                FillParentTags();
            }
        }

        public void RemoveTags(GameplayTagContainer other)
        {
            if (other.IsEmpty || IsEmpty)
            {
                return;
            }
            
            var changed = false;
            foreach (var tag in other.gameplayTags)
            {
                changed |= gameplayTags.Remove(tag);
            }

            if (changed)
            {
                FillParentTags();
            }
        }

        public void FillParentTags()
        {
            if (parentTags != null)
            {
                parentTags.Clear();
            }
            
            if (!IsEmpty)
            {
                foreach (var tag in gameplayTags)
                {
                    AddParentsForTag(tag);
                }   
            }
        }

        private void AddParentsForTag(GameplayTag tag)
        {
            var container = GameplayTagsManager.Instance.GetSingleTagContainer(tag);
            // Add Parent tags from this tag to our own
            if (container.parentTags != null && container.parentTags.Count > 0)
            {
                foreach (var parentTag in container.parentTags)
                {
                    ParentTags.AddUnique(parentTag);
                }              
            }
        }

        public readonly GameplayTag this[int index]
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return GetGameplayTag(index);
            }
        }

        public readonly GameplayTag GetGameplayTag(int index)
        {
            if (index >= 0 && gameplayTags != null && index < gameplayTags.Count)
            {
                return gameplayTags[index];
            }
            
            return GameplayTag.Empty;
        }
        
        public readonly IReadOnlyList<GameplayTag> GetGameplayTags()
        {
            return gameplayTags;
        }

        public readonly IReadOnlyList<GameplayTag> GetParentGameplayTags()
        {
            return parentTags;
        }
        
        #region Query

        /// <summary>
        /// <para>Determine if TagToCheck is present in this container, also checking against parent tags</para>
        /// <para>{"A.1"}.HasTag("A") will return True, {"A"}.HasTag("A.1") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="tagToCheck"></param>
        /// <returns>True if TagToCheck is in this container, false if it is not</returns>
        public readonly bool HasTag(in GameplayTag tagToCheck)
        {
            if (!tagToCheck.IsValid || IsEmpty)
            {
                return false;
            }

            // Check explicit and parent tag list 
            return gameplayTags.Contains(tagToCheck) || parentTags != null && parentTags.Contains(tagToCheck);
        }

        /// <summary>
        /// <para>Determine if TagToCheck is explicitly present in this container, only allowing exact matches</para>
        /// <para>{"A.1"}.HasTagExact("A") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="tagToCheck"></param>
        /// <returns>True if TagToCheck is in this container, false if it is not</returns>
        public readonly bool HasTagExact(in GameplayTag tagToCheck)
        {
            // Only check check explicit tag list
            return tagToCheck.IsValid && !IsEmpty && gameplayTags.Contains(tagToCheck);
        }

        /// <summary>
        /// <para>Checks if this container contains ANY of the tags in the specified container, also checks against parent tags</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return False</para>
        /// <para>{"A.1"}.HasAny({"A","B"}) will return True, {"A"}.HasAny({"A.1","B"}) will return False</para>
        /// </summary>
        /// <returns>True if this container has ANY of the tags of in ContainerToCheck</returns>
        public readonly bool HasAny(in GameplayTagContainer containerToCheck)
        {
            if (containerToCheck.IsEmpty || IsEmpty)
            {
                return false;
            }

            foreach (var tag in containerToCheck.gameplayTags)
            {
                if (gameplayTags.Contains(tag) || parentTags != null && parentTags.Contains(tag))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// <para>Checks if this container contains ANY of the tags in the specified container, only allowing exact matches</para>
        /// <para>{"A.1"}.HasAny({"A","B"}) will return False</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return False</para>
        /// </summary>
        /// <param name="containerToCheck"></param>
        /// <returns>True if this container has ANY of the tags of in ContainerToCheck</returns>
        public readonly bool HasAnyExact(in GameplayTagContainer containerToCheck)
        {
            if (containerToCheck.IsEmpty || IsEmpty)
            {
                return false;
            }

            foreach (var otherTag in containerToCheck.gameplayTags)
            {
                if (gameplayTags.Contains(otherTag))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// <para>Checks if this container contains ALL of the tags in the specified container, also checks against parent tags</para>
        /// <para>{"A.1","B.1"}.HasAll({"A","B"}) will return True, {"A","B"}.HasAll({"A.1","B.1"}) will return False</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return True, because there were no failed checks</para>
        /// </summary>
        /// <param name="containerToCheck"></param>
        /// <returns>True if this container has ALL of the tags of in ContainerToCheck, including if ContainerToCheck is empty</returns>
        public readonly bool HasAll(in GameplayTagContainer containerToCheck)
        {
            if (containerToCheck.IsEmpty)
            {
                return true;
            }
            
            if (IsEmpty)
            {
                return false;
            }

            foreach (var otherTag in containerToCheck.gameplayTags)
            {
                if (!gameplayTags.Contains(otherTag) && (parentTags == null || !parentTags.Contains(otherTag)))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// <para>Checks if this container contains ALL of the tags in the specified container, only allowing exact matches</para>
        /// <para>{"A.1","B.1"}.HasAll({"A","B"}) will return False</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return True, because there were no failed checks</para>
        /// </summary>
        /// <param name="containerToCheck"></param>
        /// <returns>True if this container has ALL of the tags of in ContainerToCheck, including if ContainerToCheck is empty</returns>
        public readonly bool HasAllExact(in GameplayTagContainer containerToCheck)
        {
            if (containerToCheck.IsEmpty)
            {
                return true;
            }

            if (IsEmpty)
            {
                return false;
            }

            foreach (var otherTag in containerToCheck.gameplayTags)
            {
                if (!gameplayTags.Contains(otherTag))
                {
                    return false;
                }
            }

            return true;
        }
        
        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match against any of the gameplayTag, expanding parents
        /// </summary>
        /// <param name="gameplayTag">The gameplayTag to filter against</param>
        /// <returns>A GameplayTagContainer containing the filtered tags</returns>
        public readonly GameplayTagContainer Filter(in GameplayTag gameplayTag)
        {
            var resultContainer = new GameplayTagContainer();
            Filter(gameplayTag, ref resultContainer);

            return resultContainer;
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match against any of the gameplayTag, expanding parents
        /// </summary>
        /// <param name="gameplayTag">The gameplayTag to filter against</param>
        /// <param name="resultContainer"></param>
        /// <returns>A GameplayTagContainer containing the filtered tags</returns>
        public readonly void Filter(in GameplayTag gameplayTag, ref GameplayTagContainer resultContainer)
        {
            if (!IsEmpty)
            {
                foreach (var tag in gameplayTags)
                {
                    if (tag.MatchesTag(gameplayTag))
                    {
                        resultContainer.AddTagFast(tag);
                    }
                }   
            }
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match against any of the tags in OtherContainer, expanding parents
        /// </summary>
        /// <param name="otherContainer">The Container to filter against</param>
        /// <returns>A GameplayTagContainer containing the filtered tags</returns>
        public readonly GameplayTagContainer Filter(in GameplayTagContainer otherContainer)
        {
            var resultContainer = new GameplayTagContainer();
            Filter(otherContainer, ref resultContainer);

            return resultContainer;
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match against any of the tags in OtherContainer, expanding parents
        /// </summary>
        /// <param name="otherContainer">The Container to filter against</param>
        /// <param name="resultContainer"></param>
        /// <returns>A GameplayTagContainer containing the filtered tags</returns>
        public readonly void Filter(in GameplayTagContainer otherContainer, ref GameplayTagContainer resultContainer)
        {
            if (!IsEmpty)
            {
                foreach (var tag in gameplayTags)
                {
                    if (tag.MatchesAny(otherContainer))
                    {
                        resultContainer.AddTagFast(tag);
                    }
                }   
            }
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match exactly one in OtherContainer
        /// </summary>
        /// <param name="otherContainer">The Container to filter against</param>
        /// <returns>GameplayTagContainer containing the filtered tags</returns>
        public readonly GameplayTagContainer FilterExact(in GameplayTagContainer otherContainer)
        {
            var resultContainer = new GameplayTagContainer();
            if (!IsEmpty)
            {
                foreach (var tag in gameplayTags)
                {
                    if (tag.MatchesAnyExact(otherContainer))
                    {
                        resultContainer.AddTagFast(tag);
                    }
                }   
            }

            return resultContainer;
        }

        /// <summary>
        /// Checks if this container matches the given query.
        /// </summary>
        /// <param name="query">Query we are checking against</param>
        /// <returns>True if this container matches the query, false otherwise.</returns>
        public readonly bool MatchesQuery(in GameplayTagQuery query)
        {
            return query.Matches(this);
        }

        #endregion

        public void Sort()
        {
            if (isOrdered)
            {
                return;
            }

            if (gameplayTags != null && gameplayTags.Count > 1)
            {
                gameplayTags.Sort(GameplayTag.Compare);
            }

            isOrdered = true;
        }

        public void MarkNeedSort()
        {
            isOrdered = false;
        }

        public bool Equals(GameplayTagContainer other)
        {
            var count = Count;
            if (count != other.Count)
            {
                return false;
            }

            if (count == 0)
            {
                return true;
            }

            Sort();
            other.Sort();

            for (var i = 0; i < count; i++)
            {
                var tag1 = gameplayTags[i];
                var tag2 = other.gameplayTags[i];
                if (tag1 != tag2)
                {
                    return false;
                }
            }

            return true;
        }

        [MethodImpl((MethodImplOptions)256)]
        public override bool Equals(object obj)
        {
            return obj is GameplayTagContainer container && Equals(container);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator ==(GameplayTagContainer left, GameplayTagContainer right)
        {
            return left.Equals(right);
        }

        [MethodImpl((MethodImplOptions)256)]
        public static bool operator !=(GameplayTagContainer left, GameplayTagContainer right)
        {
            return !(left == right);
        }

        public override int GetHashCode()
        {
            var hash = 0;
            var count = Count;
            if (count > 0)
            {
                Sort();

                for (var i = 0; i < count; i++)
                {
                    hash = HashCode.Combine(hash, gameplayTags[i].GetHashCode());
                }
            }

            return hash;
        }

        public readonly override string ToString()
        {
            var builder = new StringBuilder();
            ToString(builder);
            return builder.ToString();
        }

        public readonly void ToString(StringBuilder builder)
        {
            var count = Count;
            if (count == 0)
            {
                builder.Append("none");
            }
            else
            {
                for (var i = 0; i < count; i++)
                {
                    builder.Append(gameplayTags[i].ToString());
                    builder.Append("   ");
                }
            }
        }

        public void Dispose()
        {
            GameplayTagContainerPool.Release(this);
        }

        public readonly Enumerator GetEnumerator()
        {
            return new Enumerator(gameplayTags);
        }
        
        readonly IEnumerator<GameplayTag> IEnumerable<GameplayTag>.GetEnumerator()
        {
            return new Enumerator(gameplayTags);
        }

        readonly IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(gameplayTags);
        }
        
        [Serializable]
        public struct Enumerator : IEnumerator<GameplayTag>
        {
            private int index;
            private GameplayTag current;
            private List<GameplayTag> list;

            internal Enumerator(List<GameplayTag> list)
            {
                index = 0;
                current = default;
                this.list = list;
            }
            
            public bool MoveNext()
            {
                if (list == null || index >= list.Count)
                {
                    current = default;
                    return false;
                }

                current = list[index];
                index += 1;
                return true;
            }

            public GameplayTag Current
            {
                get
                {
                    return current;
                }
            }

            object IEnumerator.Current
            {
                 get
                {
                    return Current;
                }
            }
            
            void IEnumerator.Reset()
            {
                index = 0;
                current = default;
            }

            public void Dispose()
            {
                
            }
        }
        
        public static readonly Comparer comparer = new Comparer();
        public class Comparer : IEqualityComparer<GameplayTagContainer>
        {
            public bool Equals(GameplayTagContainer x, GameplayTagContainer y)
            {
                return x.Equals(y);
            }

            public int GetHashCode(GameplayTagContainer container)
            {
                return container.GetHashCode();
            }
        }
    }
}