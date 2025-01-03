using Framework.Core;
using Framework.Core.Game;

namespace Examples
{
    public class TestConfig : Config
    {
        public readonly bool[][] _bool;
        public readonly byte _byte;
        public readonly sbyte _sbyte;
        public readonly char _char;
        public readonly short _short;
        public readonly ushort _ushort;
        public readonly int _int;
        public readonly uint _uint;
        public readonly long _long;
        public readonly ulong _ulong;
        public readonly float _float;
        public readonly double _double;
        public readonly string _string;
        
        public TestConfig(int id, BinaryBuffer buffer) : base(id)
        {
            buffer.Read(out _bool);
            buffer.Read(out _byte);
            buffer.Read(out _sbyte);
            buffer.Read(out _char);
            buffer.Read(out _short);
            buffer.Read(out _ushort);
            buffer.Read(out _int);
            buffer.Read(out _uint);
            buffer.Read(out _long);
            buffer.Read(out _ulong);
            buffer.Read(out _float);
            buffer.Read(out _double);
            buffer.Read(out _string);
        }

        public override string ToString()
        {
            var _b = "";
            foreach (var b in _bool)
            {
                foreach (var b1 in b)
                {
                    _b += $"{b1},";
                }
            }
            
            return $"{_b}{_byte},{_sbyte},{_char},{_short},{_ushort},{_int},{_uint},{_long},{_ulong},{_float},{_double},{_string}";
        }
    }
}