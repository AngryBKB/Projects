namespace Framework.Core.Game
{
    public class UIGroupConfig : Config
    {
        public readonly string Layer;
        // public readonly string[] Panels;
        // public readonly bool Raycast;
        public readonly bool Escapable;
        
        public UIGroupConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out Layer);
            //buffer.Read(out Panels);
            //buffer.Read(out Raycast);
            buffer.Read(out Escapable);
        }
    }
}