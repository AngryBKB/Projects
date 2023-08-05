using System.IO;
using Framework.Core;
using UnityEditor;
using UnityEngine;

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
        
        private void OnGUI()
        {
            var topRect = new Rect(0, 0, position.width, TopToolbarHeight);
            TopToolbar(topRect, TopToolbarHeight);

            if (mode == AssetsReporterMode.Summary)
            {
                if (summaryView == null)
                {
                    summaryView = new AssetsSummaryView();
                    summaryView.SetReporter(reporter);
                }

                summaryView.OnGUI(new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
            else if (mode == AssetsReporterMode.Asset)
            {
                if (assetView == null)
                {
                    assetView = new AssetsAssetView(this);
                    assetView.SetReporter(reporter);
                }
                
                assetView.OnGUI(new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
            else if (mode == AssetsReporterMode.Bundle)
            {
                if (bundleView == null)
                {
                    bundleView = new AssetsBundleView(this);
                    bundleView.SetReporter(reporter);
                }
                
                bundleView.OnGUI(new Rect(0, TopToolbarHeight, position.width, position.height - TopToolbarHeight));
            }
        }

        private void TopToolbar(Rect pos, float height)
        {
            GUILayout.BeginArea(new Rect(0, 0, pos.width, height));
            GUILayout.BeginHorizontal(EditorStyles.toolbar);
            
            var guiMode = new GUIContent(mode.ToString());
            Rect rMode = GUILayoutUtility.GetRect(guiMode, EditorStyles.toolbarDropDown);
            if (EditorGUI.DropdownButton(rMode, guiMode, FocusType.Passive, EditorStyles.toolbarDropDown))
            {
                var menu = new GenericMenu();
                for (var i = 0; i <= (int)AssetsReporterMode.Bundle; i++)
                {
                    var j = i;
                    menu.AddItem(new GUIContent(((AssetsReporterMode)j).ToString()), false, () =>
                    {
                        mode = (AssetsReporterMode)j;
                    });
                }
        
                menu.DropDown(rMode);
            }
            
            GUILayout.FlexibleSpace();
            
            var btnMode = new GUIContent("Import");
            Rect btnRMode = GUILayoutUtility.GetRect(btnMode, EditorStyles.miniButton);
            if (GUI.Button(btnRMode, btnMode))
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
            var buffer = new BinaryBuffer(bytes);
            reporter = new AssetsReporter();
            reporter.OnDeserialize(buffer);

            if (summaryView != null)
            {
                summaryView.SetReporter(reporter);
            }
            
            if (assetView != null)
            {
                assetView.SetReporter(reporter);
            }

            if (bundleView != null)
            {
                bundleView.SetReporter(reporter);
            }

            EditorPrefs.SetString(nameof(AssetsReporterWindow), Path.GetDirectoryName(path));
        }
    }
}