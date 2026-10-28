using Framework.Core;
using UnityEditor;
using UnityEngine;
using Framework.Core.Game;
using Framework.Pool;

namespace Framework.Editor
{
    [CustomEditor(typeof(Manager), true)]
    public class ManagerInspector : UnityEditor.Editor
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
            
            var manager = target as Manager;
            if (manager == null || !manager.gameObject.activeInHierarchy)
            {
                return;
            }

            using var builder = StringBuilderEx.Get();;
            manager.ToString(builder.builder);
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