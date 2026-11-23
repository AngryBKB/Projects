using System.Collections;
using System.Collections.Generic;
using Framework.Core;
using Framework.Core.Extension;
using Framework.Pool;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class QuadTreeProcedure : ExampleProcedure
    {
        private SceneAsset sceneAsset;
        private List<Asset> loadedAsset;

        private PlayerMovement playerMovement;
        private QuadTreeSceneManager quadTreeSceneManager;

        private bool hasChangeCamera = false;
        private bool orthographic = false;
        private float orthographicSize = 60f;
        
        public override IEnumerator Enter()
        {
            yield return base.Enter();
            loadedAsset = ListPool.Get<Asset>();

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
            playerMovement = gameObject.GetComponent<PlayerMovement>();
            playerMovement.onDrawGizmos += OnDrawGizmos;
            AddLoadedAsset(asset);

            sceneAsset = Assets.current.LoadScene("Scenes/QuadTree/Scene1.unity") as SceneAsset;
            yield return sceneAsset;

            yield return GameContext.ui.OpenUI(UIType.QuadTree);
            
            var camera = CameraManager.Instance.main.GetCamera();
            orthographic = camera.orthographic;
            orthographicSize = camera.orthographicSize;
            camera.orthographic = true;
            camera.orthographicSize = 55;
            hasChangeCamera = true;
            
            yield return FadeOut();
        }

        public override void Update()
        {
            base.Update();
            if (quadTreeSceneManager != null)
            {
                quadTreeSceneManager.Query(playerMovement.GetBounds());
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

            if (hasChangeCamera && CameraManager.hasInstance)
            {
                var camera = CameraManager.Instance.main.GetCamera();
                camera.orthographic = orthographic;
                camera.orthographicSize = orthographicSize;
            }

            if (playerMovement != null)
            {
                Object.Destroy(playerMovement.gameObject);
                playerMovement = null;
            }

            foreach (var asset in loadedAsset)
            {
                asset.Release();
            }

            ListPool.Release(loadedAsset);
            loadedAsset = null;
            
            GameContext.ui.CloseAllUI(true);
            yield return Assets.current.UnloadScene("Scenes/QuadTree/Scene1.unity");
            yield return base.Leave();
        }
    }
}