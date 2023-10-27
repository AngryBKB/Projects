using CommandLine;

namespace Examples
{
    public class Options
    {
        [Option('i', "ip", Required = false, Default = "127.0.0.1")]
        public string ip { get; set; }
        
        [Option('p', "port", Required = false, Default = 7788)]
        public int port { get; set; }
    }
}