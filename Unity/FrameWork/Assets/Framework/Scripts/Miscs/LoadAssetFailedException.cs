using System;

public class LoadAssetFailedException : Exception {
    public LoadAssetFailedException(string type, string path)
        : base("load " + type + " failed: " + path) {
        
    }
}