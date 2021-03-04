using UnityEngine;

namespace Framework.Core
{
    public class ResourcesAsset : Asset
    {
        internal ResourcesAsset(string name) : base(name)
        {
        }

        internal override void Load(bool async)
        {
            if (isDone)
            {
                return;
            }

            if (!async)
            {
                var assets = Resources.LoadAll(name);
                OnAssetsLoaded(assets);
            }
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            var assets = Resources.LoadAll(name);
            OnAssetsLoaded(assets);
            return false;
        }
    }
}