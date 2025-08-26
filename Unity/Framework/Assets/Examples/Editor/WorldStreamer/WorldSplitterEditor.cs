using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Examples.Editor
{
    public class WorldSplitterEditor : EditorWindow
    {
        private WorldSplitterHide worldSplitter;
        
        private Vector2 scrPos;
        private bool splitCollectionsCollapsed;

        [MenuItem("Tools//World Streamer/World Splitter")]
        private static void Init()
        {
            // Get existing open window or if none, make a new one:
            var window = GetWindow<WorldSplitterEditor>("World Splitter");
            window.Show();

            var scene = SceneManager.GetActiveScene();
            window.SceneChanged(new Scene(), scene);
            
            EditorSceneManager.activeSceneChangedInEditMode += window.SceneChanged;
        }

        private void OnEnable()
        {
            SceneView.duringSceneGui += OnSceneGUI;
        }

        private void OnGUI()
        {
            using var scope = new GUIScrollViewScope(ref scrPos, GUILayout.Width(position.width), GUILayout.Height(position.height));
            if (worldSplitter == null)
            {
                worldSplitter = FindObjectOfType<WorldSplitterHide>();

                if (worldSplitter == null)
                {
                    var gameObject = new GameObject(nameof(WorldSplitterHide));
                    gameObject.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSaveInBuild;
                    gameObject.tag = "EditorOnly";

                    worldSplitter = gameObject.AddComponent<WorldSplitterHide>();
                }
            }

            EditorGUI.BeginChangeCheck();
            worldSplitter.scenePath = EditorGUILayout.TextField("Split Folder", worldSplitter.scenePath);
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(worldSplitter);
                AssetDatabase.SaveAssets();
            }
            
            if (GUILayout.Button("Add Collection"))
            {
                CreateCollection();
            }

            EditorGUILayout.Space();
            
            var splitCollectionCount = worldSplitter.tileCollections.Count;
            splitCollectionsCollapsed = EditorGUILayout.Foldout(splitCollectionsCollapsed, "Collections: " + splitCollectionCount);
            if (splitCollectionsCollapsed)
            {
                EditorGUI.indentLevel += 1;
                for (var i = 0; i < worldSplitter.tileCollections.Count; i++)
                {
                    EditorGUILayout.BeginVertical();
                    
                    var collection = worldSplitter.tileCollections[i];
                    if (collection != null)
                    {
                        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                        EditorGUI.BeginChangeCheck();
                        
                        worldSplitter.tileCollections[i] = (WorldTileCollection)EditorGUILayout.ObjectField(collection, typeof(WorldTileCollection), false);
                        if (EditorGUI.EndChangeCheck())
                        {
                            EditorUtility.SetDirty(worldSplitter);
                            AssetDatabase.SaveAssets();
                        }
                        
                        EditorGUI.BeginChangeCheck();

                        collection.splitSize = EditorGUILayout.Vector3IntField("Split Size", collection.splitSize);
                        collection.drawGizmo = EditorGUILayout.Toggle("Draw Gizmo", collection.drawGizmo);
                        collection.gizmoColor = EditorGUILayout.ColorField("Gizmo Color", collection.gizmoColor);
                        collection.gizmoSize = EditorGUILayout.Vector3IntField("Gizmo Size", collection.gizmoSize);
                        
                        if (EditorGUI.EndChangeCheck())
                        {
                            EditorUtility.SetDirty(collection);
                            AssetDatabase.SaveAssets();
                        }
                        
                        EditorGUILayout.EndVertical();
                    }
                    else
                    {
                        EditorGUI.BeginChangeCheck();
                        EditorGUILayout.BeginHorizontal();
                        EditorGUILayout.Foldout(true, "Collection: Empty");
                        if (GUILayout.Button(new GUIContent("X", "Remove Collection."), GUILayout.Width(25)))
                        {
                            worldSplitter.tileCollections.RemoveAt(i);
                            i -= 1;
                            continue;
                        }

                        EditorGUILayout.EndHorizontal();
                        worldSplitter.tileCollections[i] = (WorldTileCollection)EditorGUILayout.ObjectField(worldSplitter.tileCollections[i], typeof(WorldTileCollection), false);


                        if (EditorGUI.EndChangeCheck())
                        {
                            EditorUtility.SetDirty(worldSplitter);
                            AssetDatabase.SaveAssets();
                        }
                    }
                    
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space();
                }

                EditorGUI.indentLevel -= 1;
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Split World"))
            {
                EditorApplication.delayCall += SplitWorld;
            }

            Random.InitState(123456789);
            if (GUILayout.Button("Random GameObjects"))
            {
                var root = GameObject.Find("Environment/Tree").transform;
                for (var i = 0; i < 1000; i++)
                {
                    var type = (PrimitiveType)Random.Range(0, 6);
                    var gameObject = GameObject.CreatePrimitive(type);
            
                    var x = Random.Range(-1000f, 1000f);
                    var z = Random.Range(-1000f, 1000f);
            
                    var transform = gameObject.transform;
                    transform.SetParent(root);
                    transform.localPosition = new Vector3(x, 0, z);
                }
            }
        }

        private void CreateCollection()
        {
            var collection = CreateInstance<WorldTileCollection>();

            var collectionPath = string.Format("{0}/{1}.asset", worldSplitter.scenePath, nameof(WorldTileCollection));
            collectionPath = AssetDatabase.GenerateUniqueAssetPath(collectionPath);
            AssetDatabase.CreateAsset(collection, collectionPath);

            worldSplitter.tileCollections.Add(collection);
            EditorUtility.SetDirty(worldSplitter);
        }

        private void SplitWorld()
        {
            EditorSceneManager.SaveOpenScenes();

            foreach (var collection in worldSplitter.tileCollections)
            {
                SplitWorld(collection);
            }

            var path = SceneManager.GetActiveScene().path;
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }
        
        private void SplitWorld(WorldTileCollection collection)
        {
            var gameObjects = new List<GameObject>();
            foreach (var path in collection.splitGameObjectParents)
            {
                var gameObject = GameObject.Find(path);
                for (var i = 0; i < gameObject.transform.childCount; i++)
                {
                    var child = gameObject.transform.GetChild(i);
                    gameObjects.Add(child.gameObject);
                }
            }

            foreach (var path in collection.splitGameObjects)
            {
                var gameObject = GameObject.Find(path);
                gameObjects.Add(gameObject);
            }
            
            var minPosition = Vector3Int.zero;
            var maxPosition = Vector3Int.zero;
            
            var tileGameObjectMap = new Dictionary<Vector3Int, List<GameObject>>();
            
            var count = gameObjects.Count;
            for (var i = 0; i < count; i++)
            {
                var gameObject = gameObjects[i];
                var transform = gameObject.transform;
                var tilePositionInt = collection.ToPositionInt(transform.position);
                if (!tileGameObjectMap.TryGetValue(tilePositionInt, out var tileGameObjects))
                {
                    tileGameObjects = new List<GameObject>();
                    tileGameObjectMap.Add(tilePositionInt, tileGameObjects);
                }

                tileGameObjects.Add(gameObject);
                
                if (i == 0)
                {
                    minPosition = tilePositionInt;
                    maxPosition = tilePositionInt;
                }
                else
                {
                    if (tilePositionInt.x < minPosition.x)
                    {
                        minPosition.x = tilePositionInt.x;
                    }
                    else if (tilePositionInt.x > maxPosition.x)
                    {
                        maxPosition.x = tilePositionInt.x;
                    }
                    
                    if (tilePositionInt.y < minPosition.y)
                    {
                        minPosition.y = tilePositionInt.y;
                    }
                    else if (tilePositionInt.y > maxPosition.y)
                    {
                        maxPosition.y = tilePositionInt.y;
                    }

                    if (tilePositionInt.z < minPosition.z)
                    {
                        minPosition.z = tilePositionInt.z;
                    }
                    else if (tilePositionInt.z > maxPosition.z)
                    {
                        maxPosition.z = tilePositionInt.z;
                    }
                }
            }
            
            collection.minPosition = minPosition;
            collection.maxPosition = maxPosition;
            
            var worldTiles = collection.worldTiles;
            worldTiles.Clear();

            var sceneDirectory = worldSplitter.scenePath;
            var tilesDirectory = string.Format("{0}/{1}_Tiles", sceneDirectory, collection.tileName);
            collection.tilePath = tilesDirectory;
            
            if (!Directory.Exists(tilesDirectory))
            {
                Directory.CreateDirectory(tilesDirectory);
            }
            
            foreach (var kv in tileGameObjectMap)
            {
                var key = kv.Key;
                var tileGameObject = new GameObject("Tile:" + key);
                var tileTransform = tileGameObject.transform;
                tileTransform.position = collection.ToPositionWorld(key);
                            
                foreach (var gameObject in kv.Value)
                {
                    gameObject.transform.SetParent(tileTransform);
                }

                var prefabName = string.Format("Tile_x{0}_y{1}_z{2}.prefab", key.x, key.y, key.z);
                var prefabPath = Path.Combine(tilesDirectory, prefabName);

                PrefabUtility.SaveAsPrefabAsset(tileGameObject, prefabPath);
                
                var tile = new WorldTile();
                tile.position = key;
                tile.asset = prefabName;

                worldTiles.Add(tile);
            }

            EditorUtility.SetDirty(collection);
            AssetDatabase.SaveAssets();
        }
        
        private void SceneChanged(Scene _, Scene __)
        {
            worldSplitter = null;
        }

        private void OnSceneGUI(SceneView sceneView)
        {
            if (worldSplitter == null)
            {
                return;
            }
            
            foreach (var collection in worldSplitter.tileCollections)
            {
                collection.DrawGizmo();
            }
        }

        private void OnDisable()
        {
            SceneView.duringSceneGui -= OnSceneGUI;
        }

        private struct GUIScrollViewScope : IDisposable
        {
            public GUIScrollViewScope(ref Vector2 scrollPosition, params GUILayoutOption[] options)
            {
                scrollPosition = GUILayout.BeginScrollView(scrollPosition, options);
            }
            
            public void Dispose()
            {
                EditorGUILayout.EndScrollView();
            }
        }
    }
}