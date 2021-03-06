namespace Framework.Core
{
    internal class PanelConfig : Config
    {
        public readonly WindowType WindowType;
        public readonly string Path;
        public readonly string Parent;

        public PanelConfig(int id, BinaryBuffer buffer) : base(id)
        {
            WindowType = (WindowType) buffer.ReadInt();
            Path = buffer.ReadString();
            Parent = buffer.ReadString();
        }
    }
}