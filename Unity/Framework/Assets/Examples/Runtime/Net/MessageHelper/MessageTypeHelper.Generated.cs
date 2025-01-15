#region Auto Generated, Dont Modify!
using System;
using System.Collections.Generic;
using Framework.Core;

namespace Examples
{
	public static partial class MessageTypeHelper
	{
		public static void GenerateInit()
		{
			typeCodes = new Dictionary<Type, ushort>(51);
			typeCodes.Add(typeof(Examples.S2C_Response), 10007);
			typeCodes.Add(typeof(Examples.C2S_Input), 10004);
			typeCodes.Add(typeof(Examples.S2C_Input), 10005);
			typeCodes.Add(typeof(Examples.S_Input), 10006);
			typeCodes.Add(typeof(Examples.C2S_Login), 10001);
			typeCodes.Add(typeof(Examples.S2C_Login), 10002);
			typeCodes.Add(typeof(Examples.C2S_LoginLan), 10501);
			typeCodes.Add(typeof(Examples.S2C_LoginLan), 10502);
			typeCodes.Add(typeof(Examples.S_Kicked), 10003);
			typeCodes.Add(typeof(Examples.C2S_Ping), 10101);
			typeCodes.Add(typeof(Examples.S2C_Ping), 10102);
			typeCodes.Add(typeof(Examples.ConnectionRequestMessage), 20001);
			typeCodes.Add(typeof(Examples.ConnectionResponseMessage), 20002);
			typeCodes.Add(typeof(Examples.ClientConnectedMessage), 20003);
			typeCodes.Add(typeof(Examples.ClientDisconnectedMessage), 20004);
			typeCodes.Add(typeof(Examples.TimeSyncMessage), 20005);
			typeCodes.Add(typeof(Examples.DisconnectReasonMessage), 20006);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_EnterRoom), 10205);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_EnterRoom), 10206);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_CreateRoom), 10201);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_CreateRoom), 10202);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_GetRooms), 10204);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_GetRooms), 10203);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_GetRoom), 10207);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_GetRoom), 10208);
			typeCodes.Add(typeof(Examples.Lockstep.S_EnterRoom), 10221);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_LeaveRoom), 10222);
			typeCodes.Add(typeof(Examples.Lockstep.S_LeaveRoom), 10231);
			typeCodes.Add(typeof(Examples.Lockstep.C_UnitCmd), 10261);
			typeCodes.Add(typeof(Examples.Lockstep.S_EnterGame), 10251);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_EnterGame), 10252);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_EnterGame), 10253);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_ExitGame), 10254);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_ExitGame), 10255);
			typeCodes.Add(typeof(Examples.Lockstep.C_GameLoading), 10256);
			typeCodes.Add(typeof(Examples.Lockstep.S_GameLoadings), 10257);
			typeCodes.Add(typeof(Examples.Lockstep.S_StartGame), 10260);
			typeCodes.Add(typeof(Examples.Lockstep.S_StepGame), 10262);
			typeCodes.Add(typeof(Examples.Lockstep.S_Login), 10503);
			typeCodes.Add(typeof(Examples.Lockstep.S_Quit), 10506);
			typeCodes.Add(typeof(Examples.Lockstep.C2S_Quit), 10504);
			typeCodes.Add(typeof(Examples.Lockstep.S2C_Quit), 10505);
			typeCodes.Add(typeof(Examples.Lockstep.S_EnterGameLan), 10507);
			typeCodes.Add(typeof(Examples.StateSync.C2S_EnterLobby), 10301);
			typeCodes.Add(typeof(Examples.StateSync.S2C_EnterLobby), 10302);
			typeCodes.Add(typeof(Examples.StateSync.S_EnterLobby), 10303);
			typeCodes.Add(typeof(Examples.StateSync.C2S_LeaveLobby), 10304);
			typeCodes.Add(typeof(Examples.StateSync.S_LeaveLobby), 10305);
			typeCodes.Add(typeof(Examples.StateSync.S_UnitState), 10308);
			typeCodes.Add(typeof(Examples.StateSync.C_UnitCommand), 10306);
			typeCodes.Add(typeof(Examples.StateSync.S_UnitCommand), 10307);

			codeTypes = new Dictionary<ushort, Type>(51);
			codeTypes.Add(10007, typeof(Examples.S2C_Response));
			codeTypes.Add(10004, typeof(Examples.C2S_Input));
			codeTypes.Add(10005, typeof(Examples.S2C_Input));
			codeTypes.Add(10006, typeof(Examples.S_Input));
			codeTypes.Add(10001, typeof(Examples.C2S_Login));
			codeTypes.Add(10002, typeof(Examples.S2C_Login));
			codeTypes.Add(10501, typeof(Examples.C2S_LoginLan));
			codeTypes.Add(10502, typeof(Examples.S2C_LoginLan));
			codeTypes.Add(10003, typeof(Examples.S_Kicked));
			codeTypes.Add(10101, typeof(Examples.C2S_Ping));
			codeTypes.Add(10102, typeof(Examples.S2C_Ping));
			codeTypes.Add(20001, typeof(Examples.ConnectionRequestMessage));
			codeTypes.Add(20002, typeof(Examples.ConnectionResponseMessage));
			codeTypes.Add(20003, typeof(Examples.ClientConnectedMessage));
			codeTypes.Add(20004, typeof(Examples.ClientDisconnectedMessage));
			codeTypes.Add(20005, typeof(Examples.TimeSyncMessage));
			codeTypes.Add(20006, typeof(Examples.DisconnectReasonMessage));
			codeTypes.Add(10205, typeof(Examples.Lockstep.C2S_EnterRoom));
			codeTypes.Add(10206, typeof(Examples.Lockstep.S2C_EnterRoom));
			codeTypes.Add(10201, typeof(Examples.Lockstep.C2S_CreateRoom));
			codeTypes.Add(10202, typeof(Examples.Lockstep.S2C_CreateRoom));
			codeTypes.Add(10204, typeof(Examples.Lockstep.C2S_GetRooms));
			codeTypes.Add(10203, typeof(Examples.Lockstep.S2C_GetRooms));
			codeTypes.Add(10207, typeof(Examples.Lockstep.C2S_GetRoom));
			codeTypes.Add(10208, typeof(Examples.Lockstep.S2C_GetRoom));
			codeTypes.Add(10221, typeof(Examples.Lockstep.S_EnterRoom));
			codeTypes.Add(10222, typeof(Examples.Lockstep.C2S_LeaveRoom));
			codeTypes.Add(10231, typeof(Examples.Lockstep.S_LeaveRoom));
			codeTypes.Add(10261, typeof(Examples.Lockstep.C_UnitCmd));
			codeTypes.Add(10251, typeof(Examples.Lockstep.S_EnterGame));
			codeTypes.Add(10252, typeof(Examples.Lockstep.C2S_EnterGame));
			codeTypes.Add(10253, typeof(Examples.Lockstep.S2C_EnterGame));
			codeTypes.Add(10254, typeof(Examples.Lockstep.C2S_ExitGame));
			codeTypes.Add(10255, typeof(Examples.Lockstep.S2C_ExitGame));
			codeTypes.Add(10256, typeof(Examples.Lockstep.C_GameLoading));
			codeTypes.Add(10257, typeof(Examples.Lockstep.S_GameLoadings));
			codeTypes.Add(10260, typeof(Examples.Lockstep.S_StartGame));
			codeTypes.Add(10262, typeof(Examples.Lockstep.S_StepGame));
			codeTypes.Add(10503, typeof(Examples.Lockstep.S_Login));
			codeTypes.Add(10506, typeof(Examples.Lockstep.S_Quit));
			codeTypes.Add(10504, typeof(Examples.Lockstep.C2S_Quit));
			codeTypes.Add(10505, typeof(Examples.Lockstep.S2C_Quit));
			codeTypes.Add(10507, typeof(Examples.Lockstep.S_EnterGameLan));
			codeTypes.Add(10301, typeof(Examples.StateSync.C2S_EnterLobby));
			codeTypes.Add(10302, typeof(Examples.StateSync.S2C_EnterLobby));
			codeTypes.Add(10303, typeof(Examples.StateSync.S_EnterLobby));
			codeTypes.Add(10304, typeof(Examples.StateSync.C2S_LeaveLobby));
			codeTypes.Add(10305, typeof(Examples.StateSync.S_LeaveLobby));
			codeTypes.Add(10308, typeof(Examples.StateSync.S_UnitState));
			codeTypes.Add(10306, typeof(Examples.StateSync.C_UnitCommand));
			codeTypes.Add(10307, typeof(Examples.StateSync.S_UnitCommand));

			handlerTypes = new Dictionary<ushort, Type>(25);
			handlerTypes.Add(10006, typeof(Examples.InputHandler));
			handlerTypes.Add(10501, typeof(Examples.LoginLanHandler));
			handlerTypes.Add(10504, typeof(Examples.QuitLanHandler));
			handlerTypes.Add(10503, typeof(Examples.LockstepLanHandler));
			handlerTypes.Add(10506, typeof(Examples.LockstepLanHandler));
			handlerTypes.Add(10507, typeof(Examples.LockstepLanHandler));
			handlerTypes.Add(10256, typeof(Examples.LockstepLanHandler));
			handlerTypes.Add(10261, typeof(Examples.LockstepLanHandler));
			handlerTypes.Add(10003, typeof(Examples.LoginHandler));
			handlerTypes.Add(20001, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(20002, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(20003, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(20004, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(20005, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(20006, typeof(Examples.NetworkMessageHandler));
			handlerTypes.Add(10221, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10231, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10251, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10257, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10260, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10262, typeof(Examples.Lockstep.LockstepHandler));
			handlerTypes.Add(10303, typeof(Examples.StateSync.EnterLobbyHandler));
			handlerTypes.Add(10305, typeof(Examples.StateSync.LeaveLobbyHandler));
			handlerTypes.Add(10307, typeof(Examples.StateSync.UnitCommandHandler));
			handlerTypes.Add(10308, typeof(Examples.StateSync.UnitStateHandler));

		}
	}
}
#endregion