using System;
using System.Collections.Generic;
using Framework.Logger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Framework.Core.Game
{
    /// <summary>
    /// 挂在 GameObject 上的 SDK 管理器。
    /// 自身负责 requestId 回调协议，平台相关发送逻辑交给内部 handler。
    /// </summary>
    public class SDKManager : Manager
    {
        private SDKManagerHandler handler;
        private readonly Dictionary<int, PendingRequest> pendingRequests = new Dictionary<int, PendingRequest>(128);
        private int nextRequestId;

        private sealed class PendingRequest
        {
            public SDKType type;
            public Callback<string> callback;
        }

        private void Awake()
        {
            handler = SDKManagerHandlerFactory.Create();
        }

        // Android 端必须原样回传 requestId。
        // 返回本次分配的 requestId；0 表示没有注册回调。
        public int SendUnityMessage(SDKType type, string msg = "", Callback<string> onReceiveASMessage = null)
        {
            var requestId = 0;
            if (onReceiveASMessage != null)
            {
                requestId = ++nextRequestId;
                pendingRequests[requestId] = new PendingRequest {type = type, callback = onReceiveASMessage};
            }

            if (handler == null || !handler.SendMessage(type, msg, requestId))
            {
                if (requestId != 0)
                {
                    pendingRequests.Remove(requestId);
                }
            }

            return requestId;
        }

        // 由 Android 端通过 UnitySendMessage 调用：
        // {"type": 0, "msg": "...", "requestId": 1}
        public void ReceiveASMessage(string message)
        {
            try
            {
                var jsonData = JsonConvert.DeserializeObject<JObject>(message);
                if (jsonData == null)
                {
                    Log.ErrorFormat("[SDKManager] null json from native: {0}", message);
                    return;
                }

                var typeToken = jsonData["type"];
                if (typeToken == null)
                {
                    Log.ErrorFormat("[SDKManager] missing type from native: {0}", message);
                    return;
                }

                var requestIdToken = jsonData["requestId"];
                if (requestIdToken == null)
                {
                    Log.ErrorFormat("[SDKManager] missing requestId from native: {0}", message);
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
                Log.ErrorFormat("error message from native: {0}   exception: {1}", message, e.Message);
            }
        }

        protected internal override void OnDispose()
        {
            if (handler != null)
            {
                handler.Dispose();
                handler = null;
            }

            pendingRequests.Clear();
        }
    }
}
