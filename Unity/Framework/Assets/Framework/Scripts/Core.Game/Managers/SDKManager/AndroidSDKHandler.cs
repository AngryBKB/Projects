using System;
using Framework.Logger;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Core.Game
{
    internal sealed class AndroidSDKHandler : SDKManagerHandler
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaClass bridgeClass;

        internal AndroidSDKHandler()
        {
            bridgeClass = new AndroidJavaClass("com.example.unitynative.UnityNativeBridge");
        }

        public override bool SendMessage(SDKType type, string msg, int requestId)
        {
            if (bridgeClass == null)
            {
                Log.Error("[SDKManager] Android bridge is null.");
                return false;
            }

            var jObject = new JObject
            {
                ["type"] = (int) type,
                ["msg"] = msg,
                ["requestId"] = requestId
            };

            try
            {
                bridgeClass.CallStatic("ReceiveUnityMessage", jObject.ToString());
                return true;
            }
            catch (Exception e)
            {
                Log.Exception(e);
                return false;
            }
        }

        public override void Dispose()
        {
            if (bridgeClass != null)
            {
                bridgeClass.Dispose();
                bridgeClass = null;
            }
        }
#else
        public override bool SendMessage(SDKType type, string msg, int requestId)
        {
            return false;
        }
#endif
    }
}
