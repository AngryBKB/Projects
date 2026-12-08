using System;
using System.Collections.Generic;
using Framework.Logger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Core.Game
{
    public class SDKManager : Manager
    {
        private AndroidJavaClass bridgeClass;
        private readonly Dictionary<int, PendingRequest> pendingRequests = new Dictionary<int, PendingRequest>(128);
        private int nextRequestId;

        private sealed class PendingRequest
        {
            public SDKType type;
            public Callback<string> callback;
        }

        private void Awake()
        {
#if UNITY_ANDROID
            bridgeClass = new AndroidJavaClass("com.example.unitynative.UnityNativeBridge");
#endif
        }

        // Android 端必须原样回传 requestId，否则无法精确匹配回调。
        // 返回本次分配的 requestId；0 表示没有注册回调或非 Android 平台。
        public int SendUnityMessage(SDKType type, string msg = "", Callback<string> onReceiveASMessage = null)
        {
#if UNITY_ANDROID
            var requestId = 0;
            if (onReceiveASMessage != null)
            {
                requestId = ++nextRequestId;
                pendingRequests[requestId] = new PendingRequest {type = type, callback = onReceiveASMessage};
            }

            if (bridgeClass == null)
            {
                if (requestId != 0)
                {
                    pendingRequests.Remove(requestId);
                }

                Log.Error("[SDKManager] bridgeClass is null, Android bridge not initialized.");
                return requestId;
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
            }
            catch (Exception e)
            {
                if (requestId != 0)
                {
                    pendingRequests.Remove(requestId);
                }

                Log.Exception(e);
            }

            return requestId;
#else
            return 0;
#endif
        }

        // 由 Android 端通过 UnitySendMessage 调用，message 为 JSON：
        // {"type": 0, "msg": "...", "requestId": 1}
        public void ReceiveASMessage(string message)
        {
            try
            {
                var jsonData = JsonConvert.DeserializeObject<JObject>(message);
                if (jsonData == null)
                {
                    Log.ErrorFormat("[SDKManager] null json from AS: {0}", message);
                    return;
                }

                var typeToken = jsonData["type"];
                if (typeToken == null)
                {
                    Log.ErrorFormat("[SDKManager] missing type from AS: {0}", message);
                    return;
                }

                var requestIdToken = jsonData["requestId"];
                if (requestIdToken == null)
                {
                    Log.ErrorFormat("[SDKManager] missing requestId from AS: {0}", message);
                    return;
                }

                var type = (SDKType) int.Parse(typeToken.ToString());
                var requestId = int.Parse(requestIdToken.ToString());
                if (requestId <= 0)
                {
                    Log.ErrorFormat("[SDKManager] invalid requestId: {0}, message: {1}", requestId, message);
                    return;
                }

                PendingRequest request;
                if (!pendingRequests.TryGetValue(requestId, out request))
                {
                    Log.ErrorFormat("[SDKManager] unknown requestId: {0}, message: {1}", requestId, message);
                    return;
                }

                pendingRequests.Remove(requestId);

                if (request.type != type)
                {
                    Log.ErrorFormat("[SDKManager] request type mismatch, expected {0}, got {1}, requestId: {2}", request.type, type, requestId);
                }

                var msg = (string) jsonData["msg"];
                try
                {
                    request.callback?.Invoke(msg);
                }
                catch (Exception e)
                {
                    Log.Exception(e);
                }
            }
            catch (Exception e)
            {
                Log.ErrorFormat("error message from AS: {0}   exception: {1}", message, e.Message);
            }
        }

        protected internal override void OnDispose()
        {
            if (bridgeClass != null)
            {
                bridgeClass.Dispose();
                bridgeClass = null;
            }

            pendingRequests.Clear();
        }
    }
}
