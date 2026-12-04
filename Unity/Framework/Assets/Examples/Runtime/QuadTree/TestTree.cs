#if UNITY_EDITOR
using UnityEditor;
using UnityEngine.InputSystem;
#endif
using UnityEngine;

namespace Examples
{
    public class TestTree : MonoBehaviour
    {
        public Transform player;
        public BoxCollider2D player2D;

        [SerializeField, Range(1, 100)]
        public int num = 10;

        public Transform prefab;
        public BoxCollider2D boxCollider2D;

        private QuadTreeSceneManager tree;

        private void Awake()
        {
            var bounds = boxCollider2D.bounds;
            tree = new QuadTreeSceneManager(new Bounds2D(bounds.center, bounds.size));

            QuadTreeData nodeDatas = null;
            
#if UNITY_EDITOR
            nodeDatas = AssetDatabase.LoadAssetAtPath<QuadTreeData>("Assets/QuadTreeData.asset");
#endif
            
            for (var i = 0; i < nodeDatas.nodeDatas.Count; i++)
            {
                var nodeData = new NodeBehaviour(nodeDatas.nodeDatas[i]);
                tree.Insert(nodeData);
            }
        }

        private void Update()
        {
            var bounds1 = player2D.bounds;
            var bounds = new Bounds2D(bounds1.center, bounds1.size);
            tree.Query(bounds);
            tree.Update();

#if UNITY_EDITOR
            if (ExampleInput.KeyPressed(Key.Space))
            {
                var nodeDatas = AssetDatabase.LoadAssetAtPath<QuadTreeData>("Assets/QuadTreeData.asset");
                if (nodeDatas == null)
                {
                    nodeDatas = ScriptableObject.CreateInstance<QuadTreeData>();
                    AssetDatabase.CreateAsset(nodeDatas, "Assets/QuadTreeData.asset");
                }

                nodeDatas.nodeDatas.Clear();
                var childs = boxCollider2D.transform.GetComponentsInChildren<BoxCollider2D>();
                foreach (var child in childs)
                {
                    if (child == boxCollider2D)
                    {
                        continue;
                    }

                    var nodeData = new NodeData();
                    
                    var bounds2 = child.bounds;
                    nodeData.bounds = new Bounds2D(bounds2.center, bounds2.size);
                    nodeDatas.nodeDatas.Add(nodeData);
                }

                EditorUtility.SetDirty(nodeDatas);
                AssetDatabase.SaveAssetIfDirty(nodeDatas);
                AssetDatabase.Refresh();
            }
#endif
        }
        
#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (tree != null)
            {
                tree.DrawGizmos();                
            }
        }
#endif
    }
}