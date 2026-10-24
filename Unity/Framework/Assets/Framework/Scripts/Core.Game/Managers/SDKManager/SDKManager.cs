using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Core.Game
{
    public class SDKManager : Manager
    {
        private AndroidJavaObject javaObject;
        private readonly Dictionary<SDKType, HashSet<Callback<string>>> sdkEvents = new Dictionary<SDKType, HashSet<Callback<string>>>(128);

        public override IEnumerator Init()
        {
#if UNITY_ANDROID
            javaObject = new AndroidJavaClass("com.unity3d.player.UnityPlayer").GetStatic<AndroidJavaObject>("currentActivity");
#endif
            yield return base.Init();
        }

        public void SendUnityMessage(SDKType type, string msg = "", Callback<string> onReceiveASMessage = null)
        {
#if UNITY_ANDROID
            if (onReceiveASMessage != null)
            {
                if (!sdkEvents.TryGetValue(type, out var events))
                {
                    events = new HashSet<Callback<string>>();
                    sdkEvents.Add(type, events);
                }

                if (!events.Add(onReceiveASMessage))
                {
                    Log.WarningFormat("send message to AS with same callback: {0}", type);
                    return;
                }
            }

            var jObject = new JObject {["type"] = (int) type, ["msg"] = msg};
            javaObject.Call("ReceiveUnityMessage", jObject.ToString());
#endif
        }

        public void ReceiveASMessage(string message)
        {
            try
            {
                var jsonData = JsonConvert.DeserializeObject<JObject>(message);//JsonMapper.ToObject(message);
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
                Log.ErrorFormat("error message from AS: {0}   exception: {1}", message, e.Message);
            }
        }

        protected override void OnDispose()
        {
            if (javaObject != null)
            {
                javaObject.Dispose();
                javaObject = null;
            }
            
            sdkEvents.Clear();
        }
    }
}