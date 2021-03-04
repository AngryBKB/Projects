using Framework.Core;
using UnityEditor;
using UnityEngine;

namespace Framework.Editor
{
    [CustomEditor(typeof(Game), true)]
    public class GameEditor : UnityEditor.Editor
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

        public override bool HasPreviewGUI()
        {
            return Application.isPlaying;
        }

        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        public override void OnPreviewGUI(Rect r, GUIStyle background)
        {
            var game = target as Game;
            if (game == null || !game.running)
            {
                return;
            }

            string text = Assets.ToString();
            text += $"\n\n\n{UIManager.Instance}";
            text += $"\n\n\n{PoolManager.Instance}";
            text += $"\n\n\n{ConfigManager.Instance}";
            text += $"\n\n\n{AudioManager.Instance}";
            text += $"\n\n\n{TimerManager.Instance}";

            GUI.Label(r, text, previewLabelStyle);
        }
    }
}