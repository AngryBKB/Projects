using System.Net;
using System.Net.Sockets;

public class Server {
    public static Server Instance = new Server();

    private Socket socket;

    public void Init(string ip, int port) {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(ip), port);
        socket.Bind(endPoint);
    }

    public void Start() {
        //socket.BeginReceiveFrom()
    }
}