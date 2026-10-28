using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using Framework.Pool;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Core.Game
{
    public class SDKManager : Manager
    {
        private AndroidJavaObject javaObject;
        private readonly Dictionary<SDKType, List<Callback<string>>> sdkEvents = new Dictionary<SDKType, List<Callback<string>>>(128);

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
                    events = new List<Callback<string>>();
                    sdkEvents.Add(type, events);
                }

                events.Add(onReceiveASMessage);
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
                    var temps = ListPool<Callback<string>>.Get();
                    try
                    {
                        temps.AddRange(events);
                        events.Clear();
                    
                        var msg = (string) jsonData["msg"];
                        foreach (var @event in temps)
                        {
                            @event.Invoke(msg);
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Exception(e);
                    }
                    finally
                    {
                        ListPool<Callback<string>>.Release(temps);
                    }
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