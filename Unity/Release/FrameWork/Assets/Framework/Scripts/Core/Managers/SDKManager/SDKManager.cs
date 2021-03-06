using System;
using System.Collections.Generic;
using LitJson;
using UnityEngine;

namespace Framework.Core
{
    public class SDKManager : MonoSingleton<SDKManager>
    {
        private AndroidJavaObject javaObject;

        private readonly Dictionary<SDKType, HashSet<Callback<string>>> sdkEvents =
            new Dictionary<SDKType, HashSet<Callback<string>>>();

        public void Init()
        {
            javaObject =
                new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
        }

        public void SendUnityMessage(SDKType type, string msg = "", Callback<string> onReceiveASMessage = null)
        {
            if (onReceiveASMessage != null)
            {
                if (!sdkEvents.TryGetValue(type, out var events))
                {
                    events = new HashSet<Callback<string>>();
                    sdkEvents.Add(type, events);
                }

                if (!events.Add(onReceiveASMessage))
                {
                    Debug.LogWarning($"[SDKManager:SendUnityMessage] send message to AS with same callback: {type}");
                    return;
                }
            }

            var jsonData = new JsonData {["type"] = (int) type, ["msg"] = msg};
            javaObject.Call("ReceiveUnityMessage", jsonData.ToJson());
        }

        public void ReceiveASMessage(string message)
        {
            try
            {
                var jsonData = JsonMapper.ToObject(message);
                var type = (SDKType) int.Parse(jsonData["type"].ToString());
                if (sdkEvents.TryGetValue(type, out var events))
                {
                    var msg = (string) jsonData["msg"];
                    foreach (var @event in events)
                    {
                        @event.Invoke(msg);
                    }

                    events.Clear();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SDKManager:ReceiveASMessage] error message from AS: {message}   exception: {e.Message}");
            }
        }

        public void Dispose()
        {
            javaObject.Dispose();
            sdkEvents.Clear();
        }
    }
}