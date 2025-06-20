namespace Framework.Core.Game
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
            buffer.Read(out Asset);
            buffer.Read(out GroupId);
            //buffer.Read(out Layer);
            buffer.Read(out int style);
            Style = (UIStyle) style;
            
            buffer.Read(out Closable);
        }
    }

    public enum UIStyle
    {
        Fullscreen,
        Popup
    }
}