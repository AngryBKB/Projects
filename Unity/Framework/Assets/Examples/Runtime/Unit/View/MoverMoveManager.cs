using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class MoverMoveManager : MonoSingleton<MoverMoveManager>
    {
        private Asset asset;
        private readonly Dictionary<int, List<MoverMoveData>> datas = new Dictionary<int, List<MoverMoveData>>();
        private readonly Dictionary<int, List<MoverMoveData>> tickDatas = new Dictionary<int, List<MoverMoveData>>();
        private readonly List<Transform> parents = new List<Transform>();
        private readonly Queue<GameObject> pool = new Queue<GameObject>();

        private void Awake()
        {
            gameObject.SetActive(false);
            var go = new GameObject("datas");
            var tran = go.transform;
            tran.SetParent(transform);
            tran.localPosition = Vector3.zero;
            parents.Add(tran);
            
            go = new GameObject("tickDatas");
            tran = go.transform;
            tran.SetParent(transform);
            tran.localPosition = Vector3.zero;
            parents.Add(tran);
            
            go = new GameObject("pool");
            tran = go.transform;
            tran.SetParent(transform);
            tran.localPosition = Vector3.zero;
            parents.Add(tran);
        }

        public void Init()
        {
            asset = GameEntry.assets.LoadAsset("Prefabs/MoveShow.prefab");

            var parent = parents[2];
            for (var i = 0; i < 20000; i++)
            {
                var a = asset.Instantiate(parent);
                pool.Enqueue(a);
            }
        }

        public GameObject AddData(int id, MoverMoveData data)
        {
            if (!datas.TryGetValue(id, out var ds))
            {
                ds = new List<MoverMoveData>(10000);
                datas.Add(id, ds);
            }

            ds.Add(data);
            return CreatePoint(data, ds.Count, parents[0]);
        }

        private GameObject CreatePoint(MoverMoveData data, int index, Transform parent)
        {
            GameObject go;
            if (pool.Count == 0)
            {
                go = asset.Instantiate();
            }
            else
            {
                go = pool.Dequeue();
            }
            
            go.SetActive(true);
            
            var tran = go.transform;
            tran.SetParent(parent);
            tran.position = data.position;
            tran.rotation = data.rotation;
            
            var str = StringUtility.Format("{0}:{1}:{2:F6}", data.frame, index, data.deltaTime);
            go.name = str;

            var text = tran.Find("text").GetComponent<TextMesh>();
            text.text = "";
            return go;
        }

        public GameObject AddTickData(int id, MoverMoveData data)
        {
            if (!tickDatas.TryGetValue(id, out var ds))
            {
                ds = new List<MoverMoveData>(10000);
                tickDatas.Add(id, ds);
            }

            ds.Add(data);
            return CreatePoint(data, ds.Count, parents[1]);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.white;
            foreach (var ds in datas.Values)
            {
                var count = ds.Count;
                for (var i = 0; i < count; i++)
                {
                    var data = ds[i];
                    Gizmos.DrawWireSphere(data.position, 0.02f);

                    if (i > 0)
                    {
                        var preData = ds[i - 1];
                        Gizmos.DrawLine(preData.position, data.position);
                    }
                }
            }
            
            Gizmos.color = Color.red;
            foreach (var ds in tickDatas.Values)
            {
                var count = ds.Count;
                for (var i = 0; i < count; i++)
                {
                    var data = ds[i];
                    Gizmos.DrawWireSphere(data.position, 0.02f);

                    if (i > 0)
                    {
                        var preData = ds[i - 1];
                        Gizmos.DrawLine(preData.position, data.position);
                    }
                }
            }
        }
#endif

        protected override void OnDestroy()
        {
            foreach (var parent in parents)
            {
                Destroy(parent.gameObject);
            }
            
            parents.Clear();
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }
            
            base.OnDestroy();
        }
    }
}