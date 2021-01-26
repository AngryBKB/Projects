//namespace Framework.Core {
//    internal class PanelLoadInfo : ReusableClass {
//        public string type { get; private set; }
//        public object[] args { get; private set; }
//
//        protected override void OnSpawn(params object[] args) {
//            type = (string) args[0];
//            this.args = (object[]) args[1];
//        }
//
//        protected override void OnUnspawn()
//        {
//            type = null;
//            args = null;
//        }
//
//        private PanelLoadInfo() {
//			
//        }
//    }
//}