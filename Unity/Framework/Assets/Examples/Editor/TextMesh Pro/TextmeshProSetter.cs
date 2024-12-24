using UnityEditor;
using Framework.Core;

namespace Examples.Editor
{
    public static class TextMeshProSetter
    {
        [InitializeOnLoadMethod]
        public static void SetTMPSettingsInstance()
        {
            TextMeshProHelper.LoadDefaultTMPSettingsInstance();
        }
    }
}