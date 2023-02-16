using System;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    [CreateAssetMenu(menuName = "GameCamera/CameraBlendSettings", fileName = nameof(CameraBlendSettings))]
    public class CameraBlendSettings : ScriptableObject
    {
        public List<CameraBlendSetting> settings = new List<CameraBlendSetting>();
        public static readonly CameraBlendSetting defualtSeeting = new CameraBlendSetting()
        {
            lerpMethod = LerpMethod.Linear,
        };

        public CameraBlendSetting FindCameraBlendSetting(ICamera from, ICamera to)
        {
            string fromName = from == null ? "" : from.GetName();
            string toName = to == null ? "" : to.GetName();
            foreach (var setting in settings)
            {
                if (setting.from == fromName && setting.to == toName)
                {
                    return setting;
                }
            }

            return defualtSeeting;
        }
    }

    [Serializable]
    public struct CameraBlendSetting
    {
        public string from;
        public string to;
        public LerpMethod lerpMethod;
        public float duration;
    }
}