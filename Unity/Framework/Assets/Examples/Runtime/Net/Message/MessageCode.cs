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
        
        public const ushort S2C_Response = 10007;

        public const ushort C2S_Ping = 10101;
        public const ushort S2C_Ping = 10102;
        
        public const ushort C2S_EnterRoom = 10201;
        public const ushort S2C_EnterRoom = 10202;
        public const ushort S_EnterRoom = 10203;
        public const ushort C2S_LeaveRoom = 10204;
        public const ushort S_LeaveRoom = 10205;
        public const ushort C_UnitCmd = 10206;
        public const ushort S_StepRoom = 10207;
        
        public const ushort C2S_EnterLobby = 10301;
        public const ushort S2C_EnterLobby = 10302;
        public const ushort S_EnterLobby = 10303;
        public const ushort C2S_LeaveLobby = 10304;
        public const ushort S_LeaveLobby = 10305;
        public const ushort C_UnitCommand = 10306;
        public const ushort S_UnitCommand = 10307;
        public const ushort S_UnitState = 10308;

    }
}