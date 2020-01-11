using System.IO;

namespace Framework.Core {
    internal class FileSaveInfo : ReusableClass {
        public string filename { get; private set; }
        
        public object value { get; private set; }

        public FileStream stream { get; set; }
        
        public Callback<bool> onSaved { get; private set; }
        
        public bool result { get; set; }

        private FileSaveInfo() {
            
        }

        protected override void OnSpawn(params object[] args) {
            filename = (string) args[0];
            value = args[1];
            onSaved = (Callback<bool>) args[2];
        }

        protected override void OnUnspawn() {
            filename = "";
            value = null;
            stream = null;
            onSaved = null;
        }
    }
}