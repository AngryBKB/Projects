namespace Examples
{
    public static class MessageCode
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
        
        public static class Lockstep
        {
            public const ushort C2S_CreateRoom = 10201;
            public const ushort S2C_CreateRoom = 10202;
            public const ushort S2C_GetRooms = 10203;
            public const ushort C2S_GetRooms = 10204;
            public const ushort C2S_EnterRoom = 10205;
            public const ushort S2C_EnterRoom = 10206;
            public const ushort C2S_GetRoom = 10207;
            public const ushort S2C_GetRoom = 10208;
            
            public const ushort S_EnterRoom = 10221;
            public const ushort C2S_LeaveRoom = 10222;
            public const ushort S_LeaveRoom = 10231;

            public const ushort S_EnterGame = 10251;
            public const ushort C2S_EnterGame = 10252;
            public const ushort S2C_EnterGame = 10253;
            public const ushort C2S_ExitGame = 10254;
            public const ushort S2C_ExitGame = 10255;
            public const ushort C_GameLoading = 10256;
            public const ushort S_GameLoadings = 10257;

            public const ushort S_StartGame = 10260;
            public const ushort C_UnitCmd = 10261;
            public const ushort S_StepGame = 10262;

            public const ushort C2S_Login = 10501;
            public const ushort S2C_Login = 10502;
            public const ushort S_Login = 10503;
            public const ushort C2S_Quit = 10504;
            public const ushort S2C_Quit = 10505;
            public const ushort S_Quit = 10506;
            public const ushort S_EnterGameLan = 10507;
        }

        public static class Network
        {
            public const ushort ConnectionRequest = 20001;
            public const ushort ConnectionResponse = 20002;
            public const ushort ClientConnectedMessage = 20003;
            public const ushort ClientDisconnectedMessage = 20004;
            public const ushort TimeSyncMessage = 20005;
            public const ushort DisconnectReasonMessage = 20006;
        }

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