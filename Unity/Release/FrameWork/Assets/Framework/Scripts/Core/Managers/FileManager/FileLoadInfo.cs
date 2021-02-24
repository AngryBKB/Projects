using System.IO;

namespace Framework.Core {
    internal class FileLoadInfo : ReusableClass {
        public string filename { get; private set; }
        
        public FileStream stream { get; set; }

        public byte[] bytes { get; set; }
        
        public object result { get; set; }

        public Callback<object> onLoaded { get; private set; }

        private FileLoadInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            onLoaded = (Callback<object>) args[1];
        }

        protected override void OnUnspawn() {
            filename = "";
            stream = null;
            bytes = null;
            result = null;
            onLoaded = null;
        }
    }
}