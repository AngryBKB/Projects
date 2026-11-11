using System.Collections.Generic;
using UnityEngine;
using Framework.Logger;

namespace Framework.GameplayTags
{
    public class GameplayTagsManager
    {
        public static readonly GameplayTagsManager Instance = new GameplayTagsManager();
        private readonly Dictionary<string, GameplayTagNode> tagNodeMaps = new Dictionary<string, GameplayTagNode>(16);

        private GameplayTagsManager()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Init(GameplayTagAsset.defaultForEditor);
            }
#endif
        }

        public void Init(GameplayTagAsset asset)
        {
            if (asset == null)
            {
                return;
            }
            
            tagNodeMaps.Clear();
            var tags = new List<string>(16);
            asset.GetTags(tags);
            var depth = 0;
            
            var parentTags = new List<GameplayTag>(16);
            foreach (var tag in tags)
            {
                parentTags.Clear();
                GameplayTagNode lastNode = null;
                var t = "";
                var ts = tag.Split('.');
                var count = ts.Length;
                for (var i = 0; i < count; i++)
                {
                    if (i == 0)
                    {
                        t = ts[0];
                    }
                    else
                    {
                        t = string.Format("{0}.{1}", t, ts[i]);
                    }

                    var gameplayTag = new GameplayTag(t);
                    parentTags.Add(gameplayTag);

                    if (tagNodeMaps.TryGetValue(t, out var existNode))
                    {
                        lastNode = existNode;
                    }
                    else
                    {
                        var container = GameplayTagContainer.CreateFromArray(gameplayTag, parentTags);
                        var tagNode = new GameplayTagNode(gameplayTag, depth++, container, lastNode);
                        
                        if (lastNode != null)
                        {
                            lastNode.childs.Add(tagNode);
                        }
                        
                        tagNodeMaps.Add(gameplayTag.TagName, tagNode);
                        lastNode = tagNode;
                    }
                }
            }
        }

        public GameplayTag RequestGameplayTag(string tagName, bool errorIfNotFound = true)
        {
            if (tagNodeMaps.TryGetValue(tagName, out var tagNode))
            {
                return tagNode.tag;
            }

            if (errorIfNotFound)
            {
                Log.ErrorFormat($"Requested Gameplay Tag {0} was not found, tags must be loaded from asset config", tagName);
            }

            return GameplayTag.Empty;
        }
        
        public bool TryRequestGameplayTag(string tagName, out GameplayTag gameplayTag, bool errorIfNotFound = true)
        {
            if (tagNodeMaps.TryGetValue(tagName, out var tagNode))
            {
                gameplayTag = tagNode.tag;
                return true;
            }

            if (errorIfNotFound)
            {
                Log.ErrorFormat($"Requested Gameplay Tag {0} was not found, tags must be loaded from asset config", tagName);
            }

            gameplayTag = GameplayTag.Empty;
            return false;
        }

        public bool CheckIsValid(in GameplayTag gameplayTag)
        {
            return gameplayTag.IsValid && tagNodeMaps.ContainsKey(gameplayTag.TagName);
        }

        public bool CheckIsValid(string tagName)
        {
            return !string.IsNullOrEmpty(tagName) && tagNodeMaps.ContainsKey(tagName);
        }

        public bool CheckIsValid(GameplayTagContainer container)
        {
            foreach (var tag in container.GameplayTags)
            {
                if (!CheckIsValid(tag))
                {
                    return false;
                }
            }
            
            return true;
        }

        public GameplayTagContainer GetSingleTagContainer(in GameplayTag tag)
        {
            if (tag.IsValid && tagNodeMaps.TryGetValue(tag.TagName, out var tagNode))
            {
                return tagNode.singleContainer;
            }

            return GameplayTagContainer.Empty;
        }

        public GameplayTagNode GetGameplayTagNode(in GameplayTag tag)
        {
            if (tag.IsValid)
            {
                if (tagNodeMaps.TryGetValue(tag.TagName, out var node))
                {
                    return node;
                }
            }

            return null;
        }

        public static void AddChildrenTags(ref GameplayTagContainer tags, GameplayTagNode node, bool recurve = true)
        {
            foreach (var child in node.childs)
            {
                tags.AddTag(child.tag);
                if (recurve)
                {
                    AddChildrenTags(ref tags, child);
                }
            }
        }

        public int GameplayTagsMatchDepth(in GameplayTag left, in GameplayTag right)
        {
            var leftDepth = -1;
            if (left.IsValid && tagNodeMaps.TryGetValue(left.TagName, out var node))
            {
                leftDepth = node.depth;
            }

            var rightDepth = -1;
            if (right.IsValid && tagNodeMaps.TryGetValue(right.TagName, out node))
            {
                rightDepth = node.depth;
            }

            return leftDepth - rightDepth;
        }
    }
}
