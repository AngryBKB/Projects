using UnityEngine;

namespace Framework.Core
{
    [CreateAssetMenu(menuName="Framework/Settings/UI Settings")]
    public class UISettings : ScriptableObject
    {
        public Vector2 referenceResolution = new Vector2(960, 540);
        public float OrthographicSize = 5;
        public string[] panelNames = { "Back", "Main", "Top" };
    }
}