using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class AssetBundleRecord : ScriptableObject {
    public List<string> directorys = new List<string>();
    public List<string> files = new List<string>();
}
