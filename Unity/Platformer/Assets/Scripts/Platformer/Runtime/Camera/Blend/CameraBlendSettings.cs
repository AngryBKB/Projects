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
            lerpMethod = LerpMethod.Linear
        };
        
        public const string AnyCamera = "Any";

        public CameraBlendSetting FindCameraBlendSetting(ICamera from, ICamera to)
        {
            string fromName = from == null ? AnyCamera : from.GetName();
            string toName = to == null ? AnyCamera : to.GetName();
            foreach (var setting in settings)
            {
                if ((setting.from == fromName || setting.from == AnyCamera) && (setting.to == toName || setting.to == AnyCamera))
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