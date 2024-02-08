using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class GO_Reusable : ReusableObject
    {
        protected override void OnSpawn(params object[] args)
        {
            Log.Debug("spawn go " + args[0]);
            //transform.SetParent(UIManager.Instance.uiRoot.canvas.transform);
            transform.localScale = Vector3.one;
            transform.localPosition = (Vector3) args[0];
        }

        protected override void OnUnspawn()
        {
            Log.Debug("unspawn go");
        }
    }
}