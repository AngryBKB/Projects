using Framework.Logger;
using UnityEngine;
using Framework.Core.Game;

namespace Examples
{
    public class GO_Reusable : ReusableObject
    {
        protected override void OnSpawn(params object[] args)
        {
            var position = (Vector3) args[0];
            Log.DebugFormat("spawn go {0}", position);
            //transform.SetParent(UIManager.Instance.uiRoot.canvas.transform);
            transform.localScale = Vector3.one;
            transform.localPosition = position;
        }

        protected override void OnUnspawn()
        {
            Log.Debug("unspawn go");
        }
    }
}