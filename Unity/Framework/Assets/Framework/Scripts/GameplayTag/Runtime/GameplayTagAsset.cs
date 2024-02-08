using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.GameplayTags
{
    [CreateAssetMenu(menuName = "GameplayTag/GameplayTagAsset")]
    public partial class GameplayTagAsset : ScriptableObject
    {
        public List<string> tags;

        public void GetTags(List<string> list)
        {
            if (list == null)
            {
                return;
            }
            
            list.AddRange(tags);
        }

        public void GetGameplayTagList(List<GameplayTag> list)
        {
            if (list == null)
            {
                return;
            }
            
            foreach (var tag in tags)
            {
                list.Add(new GameplayTag(tag));
            }
        }

        public void GetGameplayTags(List<GameplayTag> list)
        {
            HashSet<string> tagNames = new HashSet<string>();

            foreach (var tag in tags)
            {
                var ts = tag.Split('.');
                for (int i = 0; i < ts.Length; i++)
                {
                    string t = ts[0];
                    for (int j = 1; j < i + 1; j++)
                    {
                        t = string.Format("{0}.{1}", t, ts[j]);
                    }

                    tagNames.Add(t);
                }
            }

            foreach (var tagName in tagNames)
            {
                list.Add(new GameplayTag(tagName));
            }
        }
    }
    
#if UNITY_EDITOR
    public partial class GameplayTagAsset
    {
        private const string DefaultAssetPath = "Assets/Contents/ScriptableAssets/GameplayTagAsset.asset";
        public static GameplayTagAsset defaultForEditor
        {
            get
            {
                var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<GameplayTagAsset>(DefaultAssetPath);
                if (asset == null)
                {
                    asset = CreateInstance<GameplayTagAsset>();
                    asset.tags = new List<string>();
                    UnityEditor.AssetDatabase.CreateAsset(asset, DefaultAssetPath);
                    UnityEditor.AssetDatabase.SaveAssets();
                    UnityEditor.AssetDatabase.Refresh();
                }
                
                return asset;
            }
        }
        
        public bool AddTagForEditor(string tagName)
        {
            bool replaced = false;
            var count = tags.Count;
            for (int i = 0; i < count; i++)
            {
                var tag = tags[i];
                if (string.Equals(tag, tagName, StringComparison.CurrentCulture))
                {
                    return false;
                }

                if (tag.Length > tagName.Length && tag[tagName.Length] == '.' && tag.StartsWith(tagName, StringComparison.CurrentCulture))
                {
                    return false;
                }

                if (tag.Length < tagName.Length && tagName[tag.Length] == '.' && tagName.StartsWith(tag, StringComparison.CurrentCulture))
                {
                    tags[i] = tagName;
                    replaced = true;
                    break;
                }
            }

            if (!replaced)
            {
                tags.Add(tagName);
            }

            SortTags();
            return true;
        }

        public bool RemoveTagForEditor(string tagName)
        {
            var length = 0;
            var tagNames = tagName.Split('.');
            if (tagNames.Length > 1)
            {
                length = tagName.Length - tagNames[tagNames.Length - 1].Length - 1;
            }

            bool changed = false;
            var count = tags.Count;
            var tagLength = tagName.Length;
            for (int i = 0; i < count; i++)
            {
                var tag = tags[i];
                if (string.Equals(tag, tagName, StringComparison.CurrentCulture) || tag.Length > tagLength && tag[tagLength] == '.' && tag.StartsWith(tagName, StringComparison.CurrentCulture))
                {
                    tags[i] = tag.Substring(0, length);
                    changed = true;
                }
            }

            if (changed)
            {
                SortTags();
                return true;
            }

            return false;
        }

        public bool RenameTagForEditor(string oldName, string newName)
        {
            bool changed = false;
            var length = oldName.Length;
            var count = tags.Count;
            for (int i = 0; i < count; i++)
            {
                var tag = tags[i];
                if (string.Equals(tag, oldName, StringComparison.CurrentCulture) || tag.Length > length && tag[length] == '.' && tag.StartsWith(oldName, StringComparison.CurrentCulture))
                {
                    tags[i] = string.Format("{0}{1}", newName, tag.Substring(length));
                    changed = true;
                }
            }

            if (changed)
            {
                SortTags();
                return true;
            }

            return false;
        }

        private void SortTags()
        {
            tags.Sort((x, y) => string.Compare(x, y, StringComparison.CurrentCulture));
            for (int i = 0; i < tags.Count; i++)
            {
                var tag = tags[i];
                if (string.IsNullOrEmpty(tag))
                {
                    tags.RemoveAt(i);
                    i -= 1;
                    continue;
                }

                var length = tag.Length;
                for (int j = i + 1; j < tags.Count; j++)
                {
                    var t = tags[j];
                    if (string.Equals(t, tag, StringComparison.CurrentCulture) || t.Length > length && t[length] == '.' && t.StartsWith(tag, StringComparison.CurrentCulture))
                    {
                        tags.RemoveAt(i);
                        i -= 1;
                        break;
                    }
                }
            }
        }
    }
#endif
}