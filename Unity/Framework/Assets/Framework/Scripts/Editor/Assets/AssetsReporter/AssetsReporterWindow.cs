using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;
using Framework.Buffers;

namespace Framework.Editor
{
    public enum AssetsReporterMode
    {
        Summary,
        Asset,
        Bundle,
    }
    
    public class AssetsReporterWindow : EditorWindow
    {
        [MenuItem("Tools/Assets/Reporter Window", priority = 3)]
        public static void OpenDebugger()
        {
            var window = GetWindow<AssetsReporterWindow>();
            window.titleContent = new GUIContent("Reporter Window");
            window.minSize = new Vector2(430, 250);
            window.Show();
        }
        
        private AssetsReporterMode mode;

        [SerializeField]
        private AssetsSummaryView summaryView;
        
        [SerializeField]
        private AssetsAssetView assetView;

        [SerializeField]
        private AssetsBundleView bundleView;

        private AssetsReporter reporter;

        private const float TopToolbarHeight = 23;

        private void OnEnable()
        {
            if (summaryView == null)
            {
                summaryView = new AssetsSummaryView();
            }
            
            if (assetView == null)
            {
                assetView = new AssetsAssetView();
            }
            
            if (bundleView == null)
            {
                bundleView = new AssetsBundleView();
            }

            summaryView.OnEnable();
            assetView.OnEnable();
            bundleView.OnEnable();
            
            summaryView.SetReporter(reporter);
            assetView.SetReporter(reporter);
            bundleView.SetReporter(reporter);
        }

        private void OnGUI()
        {
            var topRect = new Rect(0, 0, position.width, TopToolbarHeight);
            TopToolbar(topRect, TopToolbarHeight);

            if (mode == AssetsReporterMode.Summary)
            {
                summaryView.OnGUI(new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
            else if (mode == AssetsReporterMode.Asset)
            {
                assetView.OnGUI(this, new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
            else if (mode == AssetsReporterMode.Bundle)
            {
                bundleView.OnGUI(this, new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
        }

        private void TopToolbar(Rect pos, float height)
        {
            GUILayout.BeginArea(new Rect(0, 0, pos.width, height));
            GUILayout.BeginHorizontal(EditorStyles.toolbar);
            
            var content = new GUIContent(mode.ToString());
            var rect = GUILayoutUtility.GetRect(content, EditorStyles.toolbarDropDown);
            if (EditorGUI.DropdownButton(rect, content, FocusType.Passive, EditorStyles.toolbarDropDown))
            {
                var menu = new GenericMenu();
                for (var i = 0; i <= (int)AssetsReporterMode.Bundle; i++)
                {
                    var temp = (AssetsReporterMode)i;
                    menu.AddItem(new GUIContent(temp.ToString()), false, () =>
                    {
                        mode = temp;
                    });
                }
        
                menu.DropDown(rect);
            }
            
            GUILayout.FlexibleSpace();
            
            content = new GUIContent("Import");
            rect = GUILayoutUtility.GetRect(content, EditorStyles.miniButton);
            if (GUI.Button(rect, content))
            {
                EditorApplication.delayCall += OpenReporterFile;
            }
            
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void OpenReporterFile()
        {
            string folder;
            if (EditorPrefs.HasKey(nameof(AssetsReporterWindow)))
            {
                folder = EditorPrefs.GetString(nameof(AssetsReporterWindow));
                if (!Directory.Exists(folder))
                {
                    folder = Application.dataPath;
                }
            }
            else
            {
                folder = Application.dataPath;
            }
            
            var path = EditorUtility.OpenFilePanel("Import Reporter", folder, "bytes");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var bytes = IOUtility.ReadAllBytes(path);
            using var buffer = BinaryBufferPool.Get(bytes);
            reporter = new AssetsReporter();
            reporter.OnDeserialize(buffer);

            summaryView.SetReporter(reporter);
            assetView.SetReporter(reporter);
            bundleView.SetReporter(reporter);
            
            EditorPrefs.SetString(nameof(AssetsReporterWindow), Path.GetDirectoryName(path));
        }
    }
}