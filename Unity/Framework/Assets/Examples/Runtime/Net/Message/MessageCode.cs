namespace Examples
{
    public class MessageCode
    {
        public const ushort C2S_Login = 10001;
        public const ushort S2C_Login = 10002;
        public const ushort S_Kicked = 10003;
        
        public const ushort C2S_Input = 10004;
        public const ushort S2C_Input = 10005;
        public const ushort S_Input = 10006;
        
        public const ushort S2C_OK = 10007;

        public const ushort C2S_Ping = 20001;
        public const ushort S2C_Ping = 20002;
        
        public const ushort C2S_EnterRoom = 30001;
        public const ushort S2C_EnterRoom = 3002;
        public const ushort S_EnterRoom = 30003;
        public const ushort C2S_LeaveRoom = 30004;
        public const ushort S_LeaveRoom = 30005;
    }
}