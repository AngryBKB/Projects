using TMPro;
using System.Reflection;
using UnityEngine;

namespace Framework.Core
{
    public static class TextMeshProHelper
    {
#if UNITY_EDITOR
        private const string TMP_SettingsPathEditor = "Assets/Contents/TextMesh Pro/TMP Settings.asset";
#endif
        private const string TMP_SettingsPathRuntime = "TextMesh Pro/TMP Settings.asset";
        
        public static void LoadDefaultTMPSettingsInstance()
        {
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                LoadDefaultTMPSettingsInstanceRuntime();
            }
            else
            {
                var instance = UnityEditor.AssetDatabase.LoadAssetAtPath<TMP_Settings>(TMP_SettingsPathEditor);
                SetTMPSettingsInstance(instance);
            }
#else
            LoadDefaultTMPSettingsInstanceRuntime();
#endif
        }

        private static void LoadDefaultTMPSettingsInstanceRuntime()
        {
            var asset = GameEntry.assets.LoadAsset<TMP_Settings>(TMP_SettingsPathRuntime);
            asset.stayInMemory = true;
            var instance = asset.Cast<TMP_Settings>();
            SetTMPSettingsInstance(instance);
        }
        
        public static void SetTMPSettingsInstance(TMP_Settings instance)
        {
            var type = typeof(TMP_Settings);
            var fieldInfo = type.GetField("s_Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            fieldInfo.SetValue(null, instance);
        }
    }
}