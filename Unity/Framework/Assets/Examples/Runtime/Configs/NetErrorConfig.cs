using Framework.Core;

namespace Examples
{
    public class NetErrorConfig : Config
    {
        public readonly string Tip;
        
        public NetErrorConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out Tip);
        }
    }
}