#pragma warning disable CS0649
namespace Framework.Core.Game
{
    public class UIConfig : Config
    {
        public readonly string Asset;

        public readonly int GroupId;

        //public readonly string Layer;
        public readonly UIStyle Style;
        public readonly bool Closable;
    }

    public enum UIStyle
    {
        Fullscreen,
        Popup
    }
}