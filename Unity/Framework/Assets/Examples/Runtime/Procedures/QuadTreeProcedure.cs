using System.Collections;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Extention;
using Framework.Pool;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class QuadTreeProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private List<Asset> loadedAsset;

        private PlayerController playerController;
        private QuadTreeSceneManager quadTreeSceneManager;
        
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            loadedAsset = ListPool<Asset>.Get();

            var asset = Assets.current.LoadAssetAsync<QuadTreeData>("ScriptableAssets/QuadTreeData.asset");
            yield return asset;
            AddLoadedAsset(asset);
            
            var quadTreeData = asset.Cast<QuadTreeData>();
            quadTreeSceneManager = new QuadTreeSceneManager(quadTreeData.bounds2D);
            
            for (var i = 0; i < quadTreeData.nodeDatas.Count; i++)
            {
                var nodeData = new NodeBehaviour(quadTreeData.nodeDatas[i]);
                quadTreeSceneManager.Insert(nodeData);
            }
            
            asset = Assets.current.LoadAssetAsync<GameObject>("Scenes/QuadTree/Player.prefab");
            yield return asset;

            var gameObject = asset.Instantiate();
            playerController = gameObject.GetComponent<PlayerController>();
            playerController.onDrawGizmos += OnDrawGizmos;
            AddLoadedAsset(asset);

            sceneAsset = Assets.current.LoadScene("Scenes/QuadTree/Scene1.unity") as SceneAsset;
            yield return sceneAsset;

            yield return GameEntry.ui.OpenUI(UIType.NightForest);
            
            var camera = CameraManager.Instance.main.GetCamera();
            camera.orthographic = true;
            camera.orthographicSize = 55;
            
            yield return FadeOut();
        }

        public override void Update()
        {
            base.Update();
            if (quadTreeSceneManager != null)
            {
                quadTreeSceneManager.Query(playerController.GetBounds());
                quadTreeSceneManager.Update();
            }
        }
        
        public void AddLoadedAsset(Asset asset)
        {
            if (loadedAsset.Contains(asset))
            {
                asset.Release();
                return;
            }
            
            loadedAsset.Add(asset);
        }
       
        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            if (quadTreeSceneManager != null)
            {
                quadTreeSceneManager.DrawGizmos();
            }
#endif
        }
        
        public override IEnumerator Leave()
        {
            yield return FadeIn();

            foreach (var asset in loadedAsset)
            {
                asset.Release();
            }

            ListPool<Asset>.Release(loadedAsset);
            loadedAsset = null;
            
            yield return sceneAsset.UnloadAsync();
            yield return base.Leave();
        }
    }
}