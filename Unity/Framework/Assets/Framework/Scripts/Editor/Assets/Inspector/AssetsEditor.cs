using Framework.Core;
using Framework.Pool;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(Assets), true)]
    public class AssetsEditor : UnityEditor.Editor
    {
        private GUIStyle m_PreviewLabelStyle;
        protected GUIStyle previewLabelStyle
        {
            get
            {
                if (m_PreviewLabelStyle == null)
                {
                    m_PreviewLabelStyle = new GUIStyle("PreOverlayLabel")
                    {
                        richText = true,
                        alignment = TextAnchor.UpperLeft,
                        fontStyle = FontStyle.Normal
                    };
                }

                return m_PreviewLabelStyle;
            }
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background)
        {
            if (!EditorApplication.isPlaying)
            {
                return;
            }
            
            var assets = target as Assets;
            if (assets == null || !assets.gameObject.activeInHierarchy)
            {
                return;
            }

            using var builder = StringBuilderEx.Get();;
            assets.ToString(builder.builder);
            GUI.Label(r, builder.ToString(), previewLabelStyle);
        }

        public override bool HasPreviewGUI()
        {
            return Application.isPlaying;
        }

        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }
    }
}