using System;
using System.Collections.Generic;
using Framework.Logger;
using UnityEditor;
using UnityEngine;

namespace Framework.GameplayTags.Editor
{
    [CustomPropertyDrawer(typeof(GameplayTagQuery))]
    public class GameplayTagQueryDrawer : PropertyDrawer
    {
        private bool foldout;
        private float height;

        private GameplayTagQueryItemDrawer root;
        private SerializedProperty savedProperty;

        public const float SingleHeight = 18;
        
        public static readonly GUIContent IconToolbarPlus = EditorGUIUtility.TrIconContent("Toolbar Plus");
        public static readonly GUIContent IconToolbarMinus = EditorGUIUtility.TrIconContent("Toolbar Minus");

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            savedProperty = property;

            height = SingleHeight;
            position.height = height;
            EditorGUI.LabelField(position, label);
            
            foldout = EditorGUI.Foldout(position, foldout, "", true, EditorStyles.foldout);
            
            if (foldout)
            {
                CreateDrawer(property);
                DisplayDrawer(position);
            }
        }

        private void CreateDrawer(SerializedProperty property)
        {
            if (root != null)
            {
                return;
            }
            
            // var obj = property.serializedObject.targetObject;
            // var query = (GameplayTagQuery)fieldInfo.GetValue(obj);
            // query.GetQueryExpr(out var expression);

            var tagsProp = property.FindPropertyRelative("tagDictionary");
            var size = tagsProp.arraySize;
            var tags = new List<GameplayTag>(size);
            for (var i = 0; i < size; i++)
            {
                var value = tagsProp.GetArrayElementAtIndex(i).stringValue;
                if (string.IsNullOrEmpty(value))
                {
                    Log.Warning("null tag checked!");
                    continue;
                }

                tags.Add(new GameplayTag(value));
            }
            
            var streamProp = savedProperty.FindPropertyRelative("queryTokenStream");
            size = streamProp.arraySize;
            var stream = new List<ushort>(size);
            for (var i = 0; i < size; i++)
            {
                var value = streamProp.GetArrayElementAtIndex(i).intValue;
                stream.Add((ushort)value);
            }

            var query = new GameplayTagQuery
            {
                tagDictionary = tags,
                queryTokenStream = stream
            };

            query.GetQueryExpr(out var expression);
            root = CreateDrawer(expression);
            InitDrawer(root);
        }

        private static GameplayTagQueryItemDrawer CreateDrawer(GameplayTagQueryExpression expression)
        {
            var drawer = new GameplayTagQueryItemDrawer(expression);
            if (expression.UsesExprSet())
            {
                foreach (var expr in expression.exprSet)
                {
                    var child = CreateDrawer(expr);
                    child.parent = drawer;
                    drawer.childs.Add(child);
                }
            }

            return drawer;
        }

        private void InitDrawer(GameplayTagQueryItemDrawer drawer, int depth = 1)
        {
            //drawer.depth = depth;
            depth += 1;

            drawer.onItemChange = OnGameplayTagQueryItemDrawerChange;

            if (drawer.exprType.IsExprType() && drawer.childs != null)
            {
                foreach (var d in drawer.childs)
                {
                    InitDrawer(d, depth);
                }
            }
        }
        
        private void OnGameplayTagQueryItemDrawerChange(GameplayTagQueryItemDrawer drawer)
        {
            InitDrawer(root);

            if (savedProperty != null)
            {
                var query = CreateQueryFromDrawer();
                var tagsProp = savedProperty.FindPropertyRelative("tagDictionary");
                tagsProp.ClearArray();
                var tags = query.tagDictionary;
                if (tags != null)
                {
                    var count = tags.Count;
                    if (count > 0)
                    {
                        tagsProp.arraySize = count;
                        for (var i = 0; i < tags.Count; i++)
                        {
                            var element = tagsProp.GetArrayElementAtIndex(i);
                            element.FindPropertyRelative("tagName").stringValue = tags[i].TagName;
                        }
                    }
                }

                var streamProp = savedProperty.FindPropertyRelative("queryTokenStream");
                streamProp.ClearArray();
                var stream = query.queryTokenStream;
                if (stream != null)
                {
                    var count = stream.Count;
                    if (count > 0)
                    {
                        streamProp.arraySize = count;
                        for (var i = 0; i < count; i++)
                        {
                            var element = streamProp.GetArrayElementAtIndex(i);
                            element.intValue = stream[i];
                        }
                    }
                }

                savedProperty.serializedObject.ApplyModifiedProperties();
            }
        }

        private GameplayTagQuery CreateQueryFromDrawer()
        {
            var expression = CreateExpressionFromDrawer(root);
            var query = GameplayTagQuery.BuildQuery(expression);
            return query;
        }

        private static GameplayTagQueryExpression CreateExpressionFromDrawer(GameplayTagQueryItemDrawer drawer)
        {
            var expression = new GameplayTagQueryExpression
            {
                exprType = drawer.exprType
            };
            
            if (expression.UsesExprSet())
            {
                expression.exprSet = new List<GameplayTagQueryExpression>();
                if (drawer.childs != null)
                {
                    var count = drawer.childs.Count;
                    expression.exprSet = new List<GameplayTagQueryExpression>(count);

                    for (var i = 0; i < count; i++)
                    {
                        var d = drawer.childs[i];
                        var e = CreateExpressionFromDrawer(d);
                        expression.AddExpr(e);
                    }
                }
                else
                {
                    expression.exprSet = new List<GameplayTagQueryExpression>();
                }
            }
            else if (expression.UsesTagSet())
            {
                var tags = drawer.tags;
                expression.tagSet = new List<GameplayTag>(tags.Count);
                expression.AddTags(tags);
            }

            return expression;
        }
        
        private void DisplayDrawer(Rect position)
        {
            if (root == null)
            {
                return;
            }
            
            DisplayDrawer(ref position, root);
        }

        private void DisplayDrawer(ref Rect position, GameplayTagQueryItemDrawer drawer)
        {
            EditorGUI.indentLevel += 1;

            height += drawer.OnGUI(ref position);

            if (drawer.foldout && drawer.exprType.IsExprType() && drawer.childs != null)
            {
                var count = drawer.childs.Count;
                for (var i = 0; i < count; i++)
                {
                    DisplayDrawer(ref position, drawer.childs[i]);
                }
            }
            
            EditorGUI.indentLevel -= 1;
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return height;
        }
    }

    public class GameplayTagQueryItemDrawer
    {
        public List<GameplayTagQueryItemDrawer> childs;
        public GameplayTagQueryItemDrawer parent;

        //public int depth;
        public bool foldout;
        
        public GameplayTagQueryExprType exprType;
        public GameplayTagContainer tags;

        public Action<GameplayTagQueryItemDrawer> onItemChange;

        public GameplayTagQueryItemDrawer()
        {
            
        }

        public GameplayTagQueryItemDrawer(GameplayTagQueryExpression expression)
        {
            exprType = expression.exprType;
            if (expression.UsesExprSet())
            {
                childs = new List<GameplayTagQueryItemDrawer>();
            }
            else if (expression.UsesTagSet())
            {
                tags = GameplayTagContainer.CreateFromArray(expression.tagSet);
            }
        }

        public float OnGUI(ref Rect position)
        {
            var height = 0f;
            AddHeight(ref height, ref position, GameplayTagQueryDrawer.SingleHeight + 1);
            
            Rect rect;
            if (exprType.IsExprType())
            {
                rect = EditorGUI.PrefixLabel(position, new GUIContent("Expression"));

                if (childs == null)
                {
                    childs = new List<GameplayTagQueryItemDrawer>();
                }

                var rect1 = new Rect(rect.x - 48, position.y, 48, position.height);
                using (new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel))
                {
                    EditorGUI.BeginChangeCheck();
                    var count = EditorGUI.IntField(rect1, childs.Count);
                    if (EditorGUI.EndChangeCheck())
                    {
                        OnChildCountChange(count);
                    }
                }

                rect1 = new Rect(rect.x  - (48 + 15), position.y, 15, position.height);
                if (GUI.Button(rect1, GameplayTagQueryDrawer.IconToolbarPlus, "RL FooterButton"))
                {
                    OnChildCountChange(childs.Count + 1);
                }

                GUI.enabled = childs.Count > 0;
                rect1 = new Rect(rect.x  - (48 + 15 + 15), position.y, 15, position.height);
                if (GUI.Button(rect1, GameplayTagQueryDrawer.IconToolbarMinus, "RL FooterButton"))
                {
                    OnChildCountChange(childs.Count - 1);
                }

                GUI.enabled = true;
            }
            else if (exprType.IsTagType())
            {
                rect = EditorGUI.PrefixLabel(position, new GUIContent("Tag"));
            }
            else
            {
                rect = EditorGUI.PrefixLabel(position, new GUIContent("None"));
            }

            if (parent != null && parent.exprType.IsExprType())
            {
                var index = parent.childs.IndexOf(this);
                GUI.enabled = index != 0;
                if (GUI.Button(new Rect(rect.x  - (48 + 15 + 15 + 15), position.y, 15, position.height), "▲", "RL FooterButton"))
                {
                    OnChildIndexChange(index, index - 1);
                }

                GUI.enabled = index != parent.childs.Count - 1;
                
                if (GUI.Button(new Rect(rect.x  - (48 + 15 + 15 + 15 + 15), position.y, 15, position.height), "▼", "RL FooterButton"))
                {
                    OnChildIndexChange(index, index + 1);
                }
                
                GUI.enabled = true;
            }

            EditorGUI.BeginChangeCheck();
            using (new EditorGUI.IndentLevelScope(-EditorGUI.indentLevel))
            {
                exprType = (GameplayTagQueryExprType)EditorGUI.EnumPopup(rect, exprType);
            }
            
            if (EditorGUI.EndChangeCheck())
            {
                onItemChange?.Invoke(this);
            }
            
            if (exprType != GameplayTagQueryExprType.Undefined)
            {
                foldout = EditorGUI.Foldout(new Rect(position.x, position.y, position.width - rect.width, position.height), foldout, "", true, EditorStyles.foldout);
                if (foldout)
                {
                    AddHeight(ref height, ref position, 1);
                    
                    if (exprType.IsTagType())
                    {
                        EditorGUI.indentLevel += 1;
                        const float addHeight = GameplayTagQueryDrawer.SingleHeight + 1;
                        position.y += addHeight;
                        height += addHeight;
                    
                        EditorGUI.LabelField(new Rect(position.x, position.y, position.width, position.height), "Tags");

                        var h = DrawTags(new Rect(rect.x, rect.y + addHeight + 1, rect.width, rect.height));
                        h += 1;
                        
                        AddHeight(ref height, ref position, h);
                        EditorGUI.indentLevel -= 1;
                    }
                }
                else
                {
                    AddHeight(ref height, ref position, 1);
                }
            }
            else
            {
                foldout = false;
                AddHeight(ref height, ref position, 1);
            }
            
            return height;
        }

        private static void AddHeight(ref float height, ref Rect position, float add)
        {
            height += add;
            position.y += add;
        }
        
        private void OnChildCountChange(int newCount)
        {
            if (newCount == childs.Count)
            {
                return;
            }
            
            if (newCount > childs.Count)
            {
                var addCount = newCount - childs.Count;
                for (var i = 0; i < addCount; i++)
                {
                    var child = new GameplayTagQueryItemDrawer
                    {
                        parent = this
                    };
                            
                    childs.Add(child);
                }
            }
            else
            {
                var removeCount = childs.Count - newCount;
                childs.RemoveRange(newCount, removeCount);
            }

            onItemChange?.Invoke(this);
        }

        private void OnChildIndexChange(int oldIndex, int newIndex)
        {
            (parent.childs[oldIndex], parent.childs[newIndex]) = (parent.childs[newIndex], parent.childs[oldIndex]);
            onItemChange?.Invoke(this);
        }

        public float DrawTags(Rect position)
        {
            var count = tags.Count;
            if (count == 0)
            {
                GUI.Label(position, "no tag");
            }
            else
            {
                var rect = new Rect(position.x, position.y, position.width * 0.5f, position.height);
                for (var i = 0; i < count; i++)
                {
                    var tag = tags.GetGameplayTag(i);
                    var style = new GUIStyle(EditorStyles.label);
                    if (!GameplayTagsManager.Instance.CheckIsValid(tag.TagName))
                    {
                        style.normal.textColor = Color.red;
                    }

                    GUI.Label(rect, tag.TagName, style);

                    rect.y += 16;
                }
            }

            position.x += position.width * 0.5f;
            position.width *= 0.25f;

            if (GUI.Button(position, "Edit"))
            {
                List<string> selection = null;
                if (count > 0)
                {
                    selection = new List<string>();
                    for (var i = 0; i < count; i++)
                    {
                        var tag = tags.GetGameplayTag(i);
                        selection.Add(tag.TagName);
                    }
                }

                var rect = new Rect(position.x, position.y + 16, 0, 0);
                rect.position = GUIUtility.GUIToScreenPoint(rect.position);

                var view = GameplayTagAssetView.Open(rect, true, true, true);

                view.SetSelections(selection);

                view.assetView.onConfirmSelection += selections =>
                {
                    tags.Clear();
                    foreach (var s in selections)
                    {
                        tags.AddTag(new GameplayTag(s), true);
                    }

                    tags.FillParentTags();
                    tags.Sort();

                    view.Close();

                    onItemChange?.Invoke(this);
                };
            }

            position.x += position.width;
            if (GUI.Button(position, "Clear All"))
            {
                tags.Clear();
                onItemChange?.Invoke(this);
            }

            return Mathf.Max((count - 1) * 16, 0);
        }
    }
}