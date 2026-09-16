using CommandLine;
using Framework.Network;

namespace Examples
{
    public class Options
    {
        [Option('i', "ip", Required = false, Default = "0.0.0.0")]
        public string ip { get; set; }
        
        [Option('p', "port", Required = false, Default = 7788)]
        public int port { get; set; }
        
        [Option('r', "protocol", Required = false, Default = NetworkProtocol.Tcp)]
        public NetworkProtocol protocol { get; set; }
    }
}