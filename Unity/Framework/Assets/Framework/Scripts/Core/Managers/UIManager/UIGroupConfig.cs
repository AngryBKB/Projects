namespace Framework.Core
{
    public class UIGroupConfig : Config
    {
        public readonly string Canvas;
        public readonly string[] Panels;
        public readonly bool Raycast;
        public readonly bool Escapable;
        
        public UIGroupConfig(int id, BinaryBuffer buffer) : base(id)
        {
            Canvas = buffer.ReadString();
            Panels = buffer.ReadStringA();
            Raycast = buffer.ReadBool();
            Escapable = buffer.ReadBool();
        }
    }
}