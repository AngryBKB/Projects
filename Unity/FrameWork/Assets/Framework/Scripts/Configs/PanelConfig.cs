public class PanelConfig : IConfig {
    public readonly UIType UIType;
    public readonly WindowType WindowType;
    public readonly string Path;
    public readonly string Parent;
    public readonly bool Cache;

    public PanelConfig(int id, BinaryBuffer buffer) : base(id) {
        UIType = buffer.ReadEnum<UIType>();
        WindowType = buffer.ReadEnum<WindowType>();
        Path = buffer.ReadString();
        Parent = buffer.ReadString();
        Cache = buffer.ReadBool();

        if (string.IsNullOrEmpty(Parent)) {
            Parent = "Common";
        }
    }
}