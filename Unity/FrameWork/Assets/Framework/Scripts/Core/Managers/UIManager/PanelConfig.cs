namespace Framework.Core {
    internal class PanelConfig : Config {
        public readonly string UIType;
        public readonly WindowType WindowType;
        public readonly string Path;
        public readonly string Parent;
        public readonly bool Cache;

        public PanelConfig(int id, BinaryBuffer buffer) : base(id) {
            UIType = buffer.ReadString();
            WindowType = buffer.ReadEnum<WindowType>();
            Path = buffer.ReadString();
            Parent = buffer.ReadString();
            Cache = buffer.ReadBool();

            if (string.IsNullOrEmpty(Parent)) {
                Parent = "Common";
            }
        }
    }
}