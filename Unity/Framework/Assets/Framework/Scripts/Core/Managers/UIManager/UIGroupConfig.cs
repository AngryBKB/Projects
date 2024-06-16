namespace Framework.Core
{
    public class UIGroupConfig : Config
    {
        public readonly string Layer;
        // public readonly string[] Panels;
        // public readonly bool Raycast;
        public readonly bool Escapable;
        
        public UIGroupConfig(int id, BinaryBuffer buffer) : base(id)
        {
            Layer = buffer.ReadString();
            //Panels = buffer.ReadStringA();
            //Raycast = buffer.ReadBool();
            Escapable = buffer.ReadBool();
        }
    }
}