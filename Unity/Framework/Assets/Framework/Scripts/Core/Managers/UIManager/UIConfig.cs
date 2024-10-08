namespace Framework.Core
{
    public class UIConfig : Config
    {
        public readonly string Asset;

        public readonly int GroupId;

        //public readonly string Layer;
        public readonly UIStyle Style;
        public readonly bool Closable;

        public UIConfig(int id, BinaryBuffer buffer) : base(id)
        {
            Asset = buffer.ReadString();
            GroupId = buffer.ReadInt();
            //Layer = buffer.ReadString();
            Style = (UIStyle) buffer.ReadInt();
            Closable = buffer.ReadBool();
        }
    }

    public enum UIStyle
    {
        Fullscreen,
        Popup
    }
}