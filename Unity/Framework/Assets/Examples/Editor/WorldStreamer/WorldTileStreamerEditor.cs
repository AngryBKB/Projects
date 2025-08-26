using UnityEditor;
using UnityEngine;

namespace Examples.Editor
{
    [CustomEditor(typeof(WorldStreamer))]
    public class WorldTileStreamerEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            
            if (EditorApplication.isPlaying)
            {
                var streamer = (WorldStreamer) target;
                
                GUILayout.Label(string.Format("Tile WaitToLoad: {0}, Loading: {1}, WaitToUnload:{2}, Unloading: {3}", streamer.waitToLoadNum, streamer.loadingTileNum, streamer.waitToUnloadNum, streamer.unloadingTileNum));
            }
        }
    }
}