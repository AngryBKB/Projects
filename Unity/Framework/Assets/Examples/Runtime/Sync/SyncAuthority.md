# 示例同步的权威

三套同步是三份各自独立的演示。一场对局只走其中一个入口，不把三套时钟或序列化叠在一起。

## 帧同步

入口是 `LockstepProcedure`，场景是 `Scenes/Lockstep/Scene1.unity`。

权威是双方按同一条指令序列演算出来的结果。客户端上报的是操作，不是坐标。客户端的 `Examples.Lockstep.LockstepWorld` 和服务器里的帧同步世界用同一套步进；不一致时以已经排好序的指令重算，不以某一侧临时算出来的位置为准。

## 状态同步

入口是 `LobbyProcedure`，场景是 `Scenes/StateSync/Scene1.unity`。

权威是服务器上的 `Examples.StateSync.Lobby`（`VS/Server/Server/Sync/StateSync/Lobby.cs`）。它演算单位并下发 `S_UnitState`。客户端的 `Lobby` 只做显示和本地预测，类型也不是服务器那一个。位置冲突时采用服务器下发的状态。

## Netcode

入口是 `NetcodeProcedure`。场景由 `NetcodeProcedureData.scene` 指定。

权威在 Netcode 服务端，或带所有者权限的网络对象上。它使用 Netcode 自己的时钟和序列化，不读取帧同步世界，也不读取状态同步的 `Lobby`。
