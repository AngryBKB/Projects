using UnityEngine;
using Framework.Core;

namespace Examples
{
    public class NodeBehaviour : INodeBehaviour
    {
        private readonly NodeData nodeData;
        private Asset asset;
        private GameObject gameObject;

        public NodeBehaviour(NodeData nodeData)
        {
            this.nodeData = nodeData;
        }

        public Vector2 GetPosition()
        {
            return nodeData.bounds.Center;
        }

        public Bounds2D GetBounds()
        {
            return nodeData.bounds;
        }

        public void SwapIn()
        {
            if (gameObject == null)
            {
                asset = GameEntry.assets.LoadAssetAsync<GameObject>(nodeData.assetPath);
                asset.OnComplete += OnAssetLoadComplete;
            }
            else
            {
                gameObject.SetActive(true);
            }
        }

        private void OnAssetLoadComplete(Asset _)
        {
            gameObject = asset.Instantiate();
            gameObject.transform.position = GetPosition();
        }

        public void SwapOut()
        {
            if (asset != null)
            {
                asset.OnComplete -= OnAssetLoadComplete;
                asset.Release();
                asset = null;
            }
            
            if (gameObject != null)
            {
                gameObject.SetActive(false);
            }
        }
    }
}