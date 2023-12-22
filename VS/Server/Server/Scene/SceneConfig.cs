using System.Net;

namespace Examples
{
    public class SceneConfig
    {
        public string ip;
        public int port;

        public IPEndPoint ipEndPoint
        {
            get
            {
                return new IPEndPoint(IPAddress.Parse(ip), port);
            }
        }
    }
}