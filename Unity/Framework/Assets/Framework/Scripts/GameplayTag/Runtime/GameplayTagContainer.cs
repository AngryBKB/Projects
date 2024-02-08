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
        private List<GameplayTag> parentTags;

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

        public int Count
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

        public bool IsEmpty
        {
            [MethodImpl((MethodImplOptions)256)]
            get
            {
                return gameplayTags == null || gameplayTags.Count == 0;
            }
        }

        public GameplayTagContainer(GameplayTag tag)
        {
            gameplayTags = new List<GameplayTag>();
            parentTags = new List<GameplayTag>();
            isOrdered = true;
            AddTag(tag);
        }

        public GameplayTagContainer(GameplayTagContainer other)
        {
            gameplayTags = new List<GameplayTag>(other.GameplayTags);
            parentTags = new List<GameplayTag>(other.ParentTags);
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
            if (other.gameplayTags != null && other.gameplayTags.Count > 0)
            {
                if (gameplayTags == null)
                {
                    gameplayTags = new List<GameplayTag>(other.gameplayTags.Count);
                }
                else
                {
                    gameplayTags.Clear();
                }

                gameplayTags.AddRange(other.gameplayTags);
            }
            else
            {
                if (gameplayTags != null)
                {
                    gameplayTags.Clear();
                }
            }

            if (other.parentTags != null && other.parentTags.Count > 0)
            {
                if (parentTags == null)
                {
                    parentTags = new List<GameplayTag>(other.parentTags.Count);
                }
                else
                {
                    parentTags.Clear();
                }

                parentTags.AddRange(other.parentTags);
            }
            else
            {
                if (parentTags != null)
                {
                    parentTags.Clear();
                }
            }
            
            isOrdered = other.isOrdered;
        }

        public GameplayTag GetFirst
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

            foreach (var tag in other.GameplayTags)
            {
                GameplayTags.AddUnique(tag);
            }

            foreach (var tag in other.ParentTags)
            {
                ParentTags.AddUnique(tag);
            }

            isOrdered = false;
        }

        public void RemoveTag(GameplayTag tag)
        {
            if (GameplayTags.Remove(tag))
            {
                FillParentTags();
            }
        }

        public void RemoveTag(GameplayTag tag, bool deferParentTags)
        {
            if (GameplayTags.Remove(tag) && !deferParentTags)
            {
                FillParentTags();
            }
        }

        public void RemoveTags(GameplayTagContainer other)
        {
            bool changed = false;
            foreach (var tag in other.GameplayTags)
            {
                changed |= GameplayTags.Remove(tag);
            }

            if (changed)
            {
                FillParentTags();
            }
        }

        public void FillParentTags()
        {
            ParentTags.Clear();
            foreach (var tag in GameplayTags)
            {
                AddParentsForTag(tag);
            }
        }

        private void AddParentsForTag(GameplayTag tag)
        {
            var singleContainer = GameplayTagsManager.Instance.GetSingleTagContainer(tag);
            // Add Parent tags from this tag to our own
            foreach (var parentTag in singleContainer.ParentTags)
            {
                ParentTags.AddUnique(parentTag);
            }
        }

        public GameplayTag GetGameplayTag(int index)
        {
            if (index >= 0 && gameplayTags != null && index < gameplayTags.Count)
            {
                return gameplayTags[index];
            }
            
            return GameplayTag.Empty;
        }
        
        public IReadOnlyList<GameplayTag> GetGameplayTags()
        {
            return GameplayTags;
        }

        public IReadOnlyList<GameplayTag> GetParentGameplayTags()
        {
            return ParentTags;
        }
        
        #region Query

        /// <summary>
        /// <para>Determine if TagToCheck is present in this container, also checking against parent tags</para>
        /// <para>{"A.1"}.HasTag("A") will return True, {"A"}.HasTag("A.1") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="TagToCheck"></param>
        /// <returns>True if TagToCheck is in this container, false if it is not</returns>
        public bool HasTag(GameplayTag TagToCheck)
        {
            if (!TagToCheck.IsValid)
            {
                return false;
            }

            // Check explicit and parent tag list 
            return GameplayTags.Contains(TagToCheck) || ParentTags.Contains(TagToCheck);
        }

        /// <summary>
        /// <para>Determine if TagToCheck is explicitly present in this container, only allowing exact matches</para>
        /// <para>{"A.1"}.HasTagExact("A") will return False</para>
        /// <para>If TagToCheck is not Valid it will always return False</para>
        /// </summary>
        /// <param name="TagToCheck"></param>
        /// <returns>True if TagToCheck is in this container, false if it is not</returns>
        public bool HasTagExact(GameplayTag TagToCheck)
        {
            // Only check check explicit tag list
            return TagToCheck.IsValid && GameplayTags.Contains(TagToCheck);
        }

        /// <summary>
        /// <para>Checks if this container contains ANY of the tags in the specified container, also checks against parent tags</para>
        /// <para>If ContainerToCheck is empty/invalid it will always return False</para>
        /// <para>{"A.1"}.HasAny({"A","B"}) will return True, {"A"}.HasAny({"A.1","B"}) will return False</para>
        /// </summary>
        /// <returns>True if this container has ANY of the tags of in ContainerToCheck</returns>
        public bool HasAny(GameplayTagContainer ContainerToCheck)
        {
            if (ContainerToCheck.IsEmpty)
            {
                return false;
            }

            foreach (GameplayTag tag in ContainerToCheck.GameplayTags)
            {
                if (GameplayTags.Contains(tag) || ParentTags.Contains(tag))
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
        /// <param name="ContainerToCheck"></param>
        /// <returns>True if this container has ANY of the tags of in ContainerToCheck</returns>
        public bool HasAnyExact(GameplayTagContainer ContainerToCheck)
        {
            if (ContainerToCheck.IsEmpty)
            {
                return false;
            }

            foreach (GameplayTag OtherTag in ContainerToCheck.GameplayTags)
            {
                if (GameplayTags.Contains(OtherTag))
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
        /// <param name="ContainerToCheck"></param>
        /// <returns>True if this container has ALL of the tags of in ContainerToCheck, including if ContainerToCheck is empty</returns>
        public bool HasAll(GameplayTagContainer ContainerToCheck)
        {
            if (ContainerToCheck.IsEmpty)
            {
                return true;
            }

            foreach (GameplayTag OtherTag in ContainerToCheck.GameplayTags)
            {
                if (!GameplayTags.Contains(OtherTag) && !ParentTags.Contains(OtherTag))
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
        /// <param name="ContainerToCheck"></param>
        /// <returns>True if this container has ALL of the tags of in ContainerToCheck, including if ContainerToCheck is empty</returns>
        public bool HasAllExact(GameplayTagContainer ContainerToCheck)
        {
            if (ContainerToCheck.IsEmpty)
            {
                return true;
            }

            foreach (GameplayTag OtherTag in ContainerToCheck.GameplayTags)
            {
                if (!GameplayTags.Contains(OtherTag))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match against any of the tags in OtherContainer, expanding parents
        /// </summary>
        /// <param name="OtherContainer">The Container to filter against</param>
        /// <returns>A GameplayTagContainer containing the filtered tags</returns>
        public GameplayTagContainer Filter(GameplayTagContainer OtherContainer)
        {
            var ResultContainer = new GameplayTagContainer();
            foreach (GameplayTag tag in GameplayTags)
            {
                if (tag.MatchesAny(OtherContainer))
                {
                    ResultContainer.AddTagFast(tag);
                }
            }

            return ResultContainer;
        }

        /// <summary>
        /// Returns a filtered version of this container, returns all tags that match exactly one in OtherContainer
        /// </summary>
        /// <param name="OtherContainer">The Container to filter against</param>
        /// <returns>GameplayTagContainer containing the filtered tags</returns>
        public GameplayTagContainer FilterExact(GameplayTagContainer OtherContainer)
        {
            var ResultContainer = new GameplayTagContainer();
            foreach (GameplayTag tag in GameplayTags)
            {
                if (tag.MatchesAnyExact(OtherContainer))
                {
                    ResultContainer.AddTagFast(tag);
                }
            }

            return ResultContainer;
        }

        /// <summary>
        /// Checks if this container matches the given query.
        /// </summary>
        /// <param name="Query">Query we are checking against</param>
        /// <returns>True if this container matches the query, false otherwise.</returns>
        public bool MatchesQuery(GameplayTagQuery Query)
        {
            return Query.Matches(this);
        }

        #endregion

        public void Sort()
        {
            if (isOrdered)
            {
                return;
            }

            if (GameplayTags.Count > 1)
            {
                GameplayTags.Sort(GameplayTag.Compare);
            }

            isOrdered = true;
        }

        public bool Equals(GameplayTagContainer other)
        {
            var count = Count;
            if (count != other.Count)
            {
                return false;
            }

            Sort();
            other.Sort();

            for (var i = 0; i < count; i++)
            {
                var tag1 = GameplayTags[i];
                var tag2 = other.GameplayTags[i];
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

                for (int i = 0; i < count; i++)
                {
                    hash = HashCode.Combine(hash, gameplayTags[i].GetHashCode());
                }
            }

            return hash;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            ToString(builder);
            return builder.ToString();
        }

        public void ToString(StringBuilder builder)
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

        public IEnumerator<GameplayTag> GetEnumerator()
        {
            return new Enumerator(gameplayTags);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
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
    }
}