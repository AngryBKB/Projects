using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu]
public class AssetBundleRecord : ScriptableObject {
    public List<string> directories = new List<string>();
    public List<string> files = new List<string>();
}
