# PROJECT_CONTEXT

阶段一工程分析，以及阶段二至阶段五的实现记录。内容以当前仓库代码为准。未实现的聊天游标补缺和幂等机制都记为未完成，不记为已完成。

分析日期：2026-11-05。阶段二完成 TCP 与 Ping。阶段三完成服务器登录会话保留和重连 token。阶段四完成客户端进程内自动重连。阶段五完成锁步房间和状态同步大厅的全量快照。服务器工程与 `SessionTests` 已通过。Unity 2022.3.35f1 已编译客户端脚本，控制台没有 `error CS`。没有进入 Play Mode。2026-11-06 的 EntityComponent 修改另记在文末，没有为此重新编译。

## 项目工程结构

```text
Projects/
├── Unity/Framework/          Unity 2022.3 客户端与示例（本次客户端范围）
├── Unity/Platformer/         角色控制器，不在本次网络改造范围
├── Unity/Framework_clone_*   ParrelSync 本地多开克隆，不单独改
├── VS/Server/                .NET 8 独立服务器
├── VS/Client/                .NET 8 控制台连通性客户端
└── Web/Server/               资源分发，不在本次范围
```

客户端主代码：

- 框架网络：`Unity/Framework/Assets/Framework/Scripts/Network`
- 游戏入口网络：`Unity/Framework/Assets/Framework/Scripts/Core.Game/Managers/NetManager/NetManager.cs`
- 示例协议与登录：`Unity/Framework/Assets/Examples/Runtime/Net`
- 登录流程：`Unity/Framework/Assets/Examples/Runtime/Procedures/LoginProcedure.cs`
- 登录界面：`Unity/Framework/Assets/Examples/Runtime/UI/LoginUI.cs`

服务器：

- 入口：`VS/Server/Server/Program.cs`、`Game.cs`
- 监听：`VS/Server/Server/Scene/SceneNetworkComponent.cs`
- 消息处理：`VS/Server/Server/MessageHandler`（只进服务器工程）
- 玩家：`VS/Server/Server/Player`
- 持久化：`VS/Server/Server/FileHelper.cs`，JSON 文本，目录 `VS/Files` 相对服务器工作目录的 `../../../Files`

共享方式：服务器 csproj 用 `<Compile Include>` 链接 Unity 下的源文件，并用 `Server` 编译符号切开客户端代码。改共享文件必须同时看 Unity 和 `VS/Server`。

## 技术栈

| 端 | 实际情况 |
| --- | --- |
| Unity | `ProjectSettings/ProjectVersion.txt` 对应需求中的 2022.3.35f1 |
| 服务器 | `VS/Server`，.NET 8 |
| 协议默认 | `NetworkProtocol.Tcp`，端口 `7788`，`Options` 可用 `--protocol` 切到 KCP/UDP |
| 序列化 | 2 字节消息号 + Newtonsoft.Json，外层 GZip |
| 异步 | 客户端 UniTask；服务器 `Task` + `GameThread` 队列 |
| 数据库 | 无。账号与聊天写入 JSON 文本。本阶段确认不改存储方式 |
| Redis | 无 |
| TLS | 无。TCP 为明文 |

已有第三方：UniTask、HybridCLR、ParrelSync、DOTween、kcp2k、Newtonsoft.Json、CommandLine。本次不新增依赖。SHA-256 使用 `System.Security.Cryptography`，属于运行时自带 API。

## 当前网络架构

传输、会话和消息分成四层。

1. `Channel` / `TCPChannel`：一条 Socket。`SocketAsyncEventArgs` 做连接、发送、接收。
2. `Service` / `TCPService`：监听或发起连接，用 `channelId` 管理 Channel。
3. `NetworkBase`：按 `channelId` 持有 `Framework.Network.Session`。
4. `ExampleSession`：拆包后的消息端点，挂自己的 `Entity`，做请求、响应和推送分发。

线程模型：

- Socket 完成回调只把 `NetSyncArgs` 放进 `ConcurrentQueue`。
- `NetSynchronizer.Update` 在调用方线程执行真正的 Accept、Connect、Send、Receive、Close。
- 服务器主线程 `Game.Tick` 驱动 `EntitySystem` 的 Update / LateUpdate。`SceneNetworkComponent.LateUpdate` 调用 `network.Update()`。
- 登录写账号文件在线程池，完成后 `GameThread.Post` 回主线程 `FinishLogin`。
- 客户端由 `NetManager.LateUpdate` 调用 `INetwork.Update`。Unity API 留在主线程。网络回调不直接碰 Unity 对象。

客户端有两条入口，底层都是 `ExampleNetworkImpl`：

- 正式登录：`GameEntry.net`（`NetManager`）+ `Examples.Network`。`LoginProcedure` 里 `Setup`，`LoginUI` 里 `Connect`。
- 服务器场景：`SceneNetworkComponent` 监听。
- 帧同步房间另起一条 `LockstepManager` 连接，不走登录那条连接。

`Netcode` 是另一套物体同步演示（`NetworkManager`、`NetworkConnection`）。它和示例登录 TCP 不是同一条业务链路。本次断线重连只覆盖示例 TCP 登录链路，不改 Netcode、KCP、UDP。

## TCP 连接生命周期

帧格式已经存在，可以复用：

- 4 字节小端 body 长度 + body。
- `PacketParser` 用 Head/Body 状态处理粘包和半包。
- 默认最大 body 1MB，超限抛 `InvalidDataException`。
- body 是 GZip。解压后是 2 字节消息号和 JSON。

建立：

- 服务器 `Program` 创建 `Scene`，挂 `SceneNetworkComponent`、`PlayersComponent`、`ChatComponent`、`RoomsComponent`。
- `PlayersComponent` 先读 `accounts.txt`，再 `StartAccept`。
- `TCPService.Accept`：Bind、Listen(1000)、循环 Accept。
- 客户端 `TCPChannel.Connect` 后由同步器执行 `ConnectAsync`。成功则 `NoDelay = true`，开始收发，并回调 `Session.OnConnect`。

发送：

- `ExampleSession.Send` 序列化、GZip，再交给 `TCPChannel` 写长度头和 body 到 `CircularBuffer`。
- 同一 Channel 用 `isSending` 串行 `SendAsync`。

接收：

- `BytesTransferred == 0` 视为对端关闭，记 `ERR_TCPReceiveError` 并关闭 Channel。
- Socket 错误同样 `OnError` 后关闭。
- 读包异常关闭 Channel。`ExampleNetworkImpl` 把 `disconnectOnReadError` 设为 false，消息处理异常不会因此再关一次连接。

关闭：

- `CloseChannel` 默认推迟到同步器，避免在回调栈里重入。
- `TCPChannel.OnClose` 执行 Shutdown、Close、释放 `SocketAsyncEventArgs` 和缓冲。
- `NetworkBase.OnDisconnect` 回调 Session、Dispose，并从字典移除。`ExampleSession.Dispose` 会销毁该连接自己的 Entity。

当前 TCP 行为：

- 连接超时由 `TcpSettings.ConnectTimeoutMs` 控制，默认 10 秒。`TCPService.Update` 在同步器之后检查仍未连上的发起连接，超时错误码是 `ERR_TCPConnectTimeout`，并关闭该 Channel。判断用 `Stopwatch`，避免依赖 .NET 5 以上的 `Environment.TickCount64`。
- 同一 Channel 的关闭只进入一次 `Error`，避免收发错误重复关连接。
- TCP 正常关闭改打 Debug。KCP、UDP 仍走原来的 Error 日志。
- 粘包和半包仍由 `PacketParser` 处理，本阶段没有改帧格式。
- `PacketParser.Bit` 仍返回内部 `cache`。`TCPChannel` 会立刻写入发送缓冲。后续改发送路径时不能把这个数组留到下一帧再读。
- 登录和锁步可以在同一个 `TCPService` 上各有一条 Channel。本阶段没有在 `Connect` 时关掉旧连接，避免锁步连上时拆掉登录连接。无限制重连套接字留到阶段四。

## 应用层心跳

继续用 `C2S_Ping` / `S2C_Ping`，没有第二套心跳协议。

参数在 `HeartbeatConfig`，默认值：

- 客户端发送间隔 5 秒。
- 客户端静默超时 15 秒。
- 服务器静默超时 15 秒。
- 单帧计入静默的时间最多 1 秒，避免一次卡顿把所有连接判死。

客户端登录成功后按间隔发送 Ping，并用响应校正 `NetTime`。任何收到的请求、响应或推送都会清掉静默计时。超过静默时间就关闭当前连接。

服务器在成功解出当前连接上的消息后刷新该玩家的静默计时，不再只认 Ping。超时仍走 `Player.OnPingTimeout` → `session.Close()`。关闭后进入阶段三的保留流程，不立刻销毁 Player。

## 登录与进入游戏

流程：

1. `InitProcedure` 创建 `Examples.Network` 交给 `GameEntry.net`。
2. `LoginProcedure.Enter` 打开登录 UI，并对本地时间做一次 `NetTime` 同步，然后 `GameEntry.net.Setup()`、`Player.Setup()`。
3. `LoginUI.Connect` 用 IP/端口或默认 `127.0.0.1:7788` 建立 TCP，把 `ISession` 绑到 `Player.current.session`。
4. `onConnect` 后发 `C2S_Login`。本地有 `Player_Token` 时只发 token；改账号或密码会清掉 token，改走账号密码。
5. 服务器 `LoginHandler`：
   - 无 token：`TryFindOrCreateAccount`。密码明文比对。成功则 `EncryptionUtility.GenerateToken(32)` 生成 32 字节随机数（256 bit），Base64 下发，MD5 写入 `tokenHash`。`token` 字段有 `JsonIgnore`，不进 `accounts.txt`。
   - 有 token：按 MD5 在全部账号里线性查找。失败码 `ERR_Login_TokenInvalid`。
6. 若该 `playerId` 已在线，`Player.OnKick` 发送 `S_Kicked` 并关闭旧连接。
7. `PlayersComponent.AddPlayer` 新建 `Player`，按 `channelId` 放进字典，并把 Session 绑到 Player。
8. 客户端保存登录 token、重连 token、账号、IP、端口，`LoginProcedure.OnLoginSuccess` 校正服务器时间，启动 Ping，再 `GameDatabaseContainer.OnEnterGame`。重连 token 只在本次进程内使用。
9. `OnEnterGame` 对已注册的 `IGameDatabase` 依次 `BeforePullData`、并行 `PullData`、`AfterPullData`。
10. 若锁步房间需要进游戏则连房间服，否则进 `MainProcedure`。

断线：

- 已经拿到重连 token 的在线玩家断线后，由 `ClientConnection` 按退避自动重连，不回到登录界面。
- 还没有重连 token、本地离线、主动退出、重连超时、会话失效或被踢时，弹确认框，确认后 `ExitProcedure` 再回 `LoginProcedure`。
- 被踢走 `S_Kicked` 或重连返回 `ERR_Reconnect_Kicked`，清掉重连 token 并回登录。
- 服务器 `SessionComponent.OnDisconnect` 调用 `PlayersComponent.OnConnectionLost`。普通断线保留 `LoginSession` 和 Player。踢人、`CloseAll` 和保留到期才销毁。

登录 token 是“记住登录”，不是断线重连凭证。再次使用不会轮换，不绑定连接代次，成功后仍走完整登录，并踢掉旧 Player、新建 Player。

## Session、Connection、Player 的现状

需求里的三个对象，和现有名字不是一一对应的。

| 需求概念 | 现有代码 | 断线时 |
| --- | --- | --- |
| Connection | `Channel` + `Framework.Network.Session` | 连接关闭后这个对象 Dispose |
| 可保留的登录 Session | 服务器 `LoginSession` | 进入 Disconnected，到点后 Expired |
| Player | 服务器 `Examples.Player` | 普通断线保留，到期、踢人或 `CloseAll` 才销毁 |

`PlayersComponent` 同时按 `channelId` 和 `playerId` 索引。`FindPlayer` 用 `playerId`。

`Framework.Network.Session` 仍然是连接消息端点，没有改名。`LoginSession` 在 `VS/Server/Server/Player/LoginSession.cs`。

已实现：

- 普通 TCP 断开只解绑连接，不立刻 `Destroy` Player，也不立刻离开锁步房间或状态同步大厅。
- 踢人会发 `S_Kicked` 并立即销毁。控制台 `CloseAll` 也立即销毁。
- 保留时间用 `SessionRetainConfig`：空闲 180 秒，锁步等待 120 秒，大厅 120 秒，锁步对局中 45 秒。
- 登录成功时另外下发 `reconnectToken`。服务器只存 SHA-256。使用成功后轮换，旧 token 记为重放。
- 每次绑新连接把 `generation` 加一。消息进入处理前核对 `ConnectionGuard` 的代次和 channel。旧连接的后续消息丢弃。
- 重连协议是 `C2S_Reconnect` / `S2C_Reconnect`（10008 / 10009）。客户端在进程内断线后会自动发送。进程重启后不会自动发送。

状态：Connected、Disconnected、Reconnecting、Expired、Kicked、Closed。`Reconnecting` 已定义，服务器在重连请求当帧内完成校验和绑定，不会停在这个状态。到期后销毁 Player，并离开锁步房间或大厅。

## 重连 token 与现有登录 token

两者分开。

现有登录 token：

- 账号级，密码登录时轮换。
- 客户端 `PlayerPrefs` 式设置里长期保存。
- 服务端只持久化 MD5。
- 用来跳过下次输密码，并触发顶号。

重连 token：

- 只绑定一次 `LoginSession`，和登录 token 分开。
- `RandomNumberGenerator` 生成 32 字节，登录响应和重连响应里下发明文。
- 内存中只留 SHA-256，不留明文，不写日志，不写入 `accounts.txt`。
- 过期时间与 Session 保留时间一致。窗口内匹配但已超时返回 `ERR_Reconnect_TokenExpired`。会话已经清掉之后返回 `ERR_Reconnect_SessionExpired`。
- 验证成功后立即轮换。旧 token 返回 `ERR_Reconnect_TokenReplayed`。
- 校验和轮换在游戏主线程的 `TryReconnect` 里完成。
- 踢掉的 token 返回 `ERR_Reconnect_Kicked`。无效 token 返回 `ERR_Reconnect_TokenInvalid`。

冲突：需求要求 token 走 TLS。当前栈是明文 TCP，且明确不引入新传输。阶段一不自行加 TLS。风险是链路可窃听重连 token。若要 TLS，需要单独批准，并同时改客户端 Socket 与服务器监听。在批准前，重连 token 只做哈希、轮换和绑定，并在文档中保持“链路未加密”这一已知限制。

顶号策略保持现状：另一端用账号密码或登录 token 登录时踢掉旧连接。断线重连不能抢占已被新登录替换的 Session。

## 连接代次

`LoginSession` 每次绑定新 Channel 时递增 generation。服务器处理玩家消息前核对 `ConnectionGuard` 的代次和 channel。旧连接迟到的包丢弃，不关新连接。

本仓库是单进程场景，没有跨服迁移。代次只隔离同进程旧连接。不额外做跨进程 fencing，除非以后出现多实例。

## 消息协议

公共消息在 `Unity/Framework/Assets/Examples/Runtime/Net/Message`，服务器通过链接编译。

分发：`[Message]` 标消息号，`[MessageHandler]` 标处理类，`MessageTypeHelper` 初始化，`MessageDispatcher` 按号调用。

RPC：`ExampleSession.Call` 递增 `rpcId`，用字典等响应。`rpcId` 只关联一次请求和响应，进程内不持久，不能当幂等键。响应找不到回调时只打警告。

现有消息段：

| 段 | 用途 |
| --- | --- |
| 10001–10007 | 登录、踢人、输入、通用响应 |
| 10101–10103 | Ping、改名 |
| 102xx | 锁步房间 |
| 103xx | 状态同步大厅 |
| 10401–10404 | 聊天拉取与推送 |
| 105xx | 局域网锁步登录 |

后续新消息继续追加新号，不改旧号。

## 业务数据

持久化只有两份 JSON：

- `accounts.txt`：`AccountData`（账号、明文密码、tokenHash、`PlayerData`）。`PlayerData` 只有 id、name、exp。
- `chats.txt`：`ChatData` 列表。`uid` 递增，作为消息 id。

`GameDatabaseContainer` 在进游戏时全量拉取已注册模块。当前实现：

| 模块 | 行为 |
| --- | --- |
| `ChatManager` | `C2S_GetChatDatas`，按 `pullChatId` 向前取最多 10 条；在线 `S_SendChat` 推送。没有版本号。重复 uid 未去重。 |
| `RoomManager` | `C2S_GetRoom`，恢复当前锁步房间显示数据。 |

没有邮件、任务、好友、背包、装备、技能、公会、活动、成就模块。阶段六、七只接聊天、房间和玩家基础数据。不为需求清单创建空模块。

聊天接近“按 id 补缺”，但还不是版本同步：

- 服务器 `GetChatDatas` 在找到 `pullChatId` 时返回它之前的 10 条，不返回该 id 之后的新消息。
- 在线推送只发给当时在线的 Player。断线期间的新消息，重连后现有接口补不回来。
- 写文件是整表覆盖，没有和版本号绑定。

幂等：没有 RequestId，没有结果缓存。改名、发聊天、房间操作、大厅指令都可能在响应丢失后由客户端再次发送。现有可落地的幂等对象是改名和发聊天；锁步指令和大厅移动是否要幂等，放到阶段八按操作语义单独定，不提前包一层假接口。

## 运行时状态

- 锁步：`RoomsComponent` 把玩家放进房间。普通断线不离开房间。重连成功后服务器推送 `S_RoomSnapshot`（10263）：是否在房间、房间成员、房主、是否已开局、锁步地址。客户端覆盖 `RoomManager`。已经开局且锁步连接不在时，再走原来的 `C2S_EnterGame`，用已有的 `GameData` 追帧。
- 状态同步：普通断线不离开大厅。重连成功后服务器推送 `S_LobbySnapshot`（10309）：是否在大厅，以及每个单位的 id、名字和当前位置。客户端清空本地单位后按这份列表重建。
- 玩家属性只有 id、name、exp。没有生命、魔法、Buff、技能冷却、AOI。快照不含这些字段，也没有增量事件和版本确认。

## 可复用

- TCP 粘包拆包、长度上限、异步完成队列、Channel 关闭释放。
- `ExampleSession` 的消息号、JSON、GZip、Call/Reply。
- `MessageHandler` 注册方式。
- `GameThread` 回主线程。
- `Ping` 消息与 RTT。扩展它，不另起心跳协议。
- `EncryptionUtility.GenerateToken` 的随机数生成。重连哈希改用 SHA-256，不复用 MD5。
- `PlayersComponent` 的账号文件与顶号踢人。
- `GameDatabase` / `ChatManager` 的拉取和 `S_SendChat`。
- `S_Kicked` 作为踢人结果，客户端已有处理。

## 与需求的冲突和适配

1. 现有 `Session` 是连接，不是可保留登录会话。新增 `LoginSession`，不重命名现有类。
2. 断线会销毁 Player 并离开房间。保留期内改为解绑连接。踢人和 Session 到期仍销毁。
3. 登录 token 与重连 token 职责不同，协议上分字段，避免重连轮换冲掉客户端保存的登录 token。
4. 无 TLS。不在未批准时改传输。
5. 心跳已有 Ping，但超时只看 Ping，且客户端会在丢响应后停发。扩展 Ping，不做第二套计时。
6. 无主城、副本、PVP 场景类型。保留时间按空闲、锁步等待、大厅、对局中配置。
7. 无邮件、任务、背包等模块。同步框架只注册真实模块。
8. `rpcId` 不是幂等键。幂等用新的 RequestId，且只包已有的会改数据的操作。
9. 存储继续 JSON 文件。重连 token 与代次放内存，不改账号文件格式，除非实现时发现必须兼容旧档。

## 建议架构

服务器：

```text
TCP Channel 断开
    -> 若是踢人或主动关闭：LoginSession = Kicked/Closed，销毁 Player
    -> 否则：LoginSession = Disconnected，保留 Player，启动到期计时
重连：
    新 Channel
    -> 校验重连 token 哈希、过期、是否已用
    -> 绑定新 Channel，代次 +1，轮换 token
    -> 下发玩家、房间或大厅快照
    -> 聊天按最后 uid 补消息
旧 Channel 的后续消息：代次不符则丢弃
```

客户端：

- 一个连接状态机，只由网络层改状态：Disconnected、Connecting、Connected、Reconnecting、Authenticating、Restoring、Failed、Kicked、SessionExpired。
- 业务模块不直接改连接状态。
- 断线后停止普通请求。指数退避 1、2、4、8、10、15 秒，之后封顶 15 秒，加 0～20% 抖动。总期限默认 120 秒，可配置。
- 同一时刻只有一个重连任务。
- 重连成功不走创角，不重新弹登录。Session 过期或被踢才回登录。
- 高优先级（玩家基础、房间或大厅）完成后再开放依赖它们的操作。聊天失败只重试该模块，不关 TCP。

业务同步：

- 在现有 `IGameDatabase` 上增加版本或游标，不另起一套平行管理器，除非接聊天时发现接口不够。
- 聊天以 `uid` 为游标。在线继续用 `S_SendChat`。重连请求 `lastUid` 之后的消息；缺口或历史不完整时拉可恢复的全量窗口。
- 客户端先应用数据，再推进本地游标。

## 计划修改的文件

阶段一至阶段三已完成。阶段四及之后确认前不改对应文件。

阶段二已经改过：

- `Unity/Framework/Assets/Framework/Scripts/Network/Tcp/TCPChannel.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/Tcp/TCPService.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/Service/Service.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/NetworkBase.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/NetError.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/SilenceTimer.cs`
- `Unity/Framework/Assets/Framework/Scripts/Network/TcpSettings.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/HeartbeatConfig.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/PingComponent.cs`（仅客户端）
- `VS/Server/Server/Player/PingComponent.cs`（仅服务器）
- `Unity/Framework/Assets/Examples/Runtime/Net/ExampleSession.cs`
- `VS/Server/Network/Network.csproj`
- `VS/Server/Server/Server.csproj`
- `VS/Server/TcpTests` 本地测试程序，无新增 NuGet

阶段三已经改过：

- `VS/Server/Server/Player/LoginSession.cs`
- `VS/Server/Server/Player/ConnectionGuard.cs`
- `VS/Server/Server/Player/PlayersComponent.cs`
- `VS/Server/Server/Player/Player.cs`
- `VS/Server/Server/Player/PingComponent.cs`
- `VS/Server/Server/Unit/Unit.cs`
- `VS/Server/Server/MessageHandler/LoginHandler.Server.cs`
- `VS/Server/Server/MessageHandler/ReconnectHandler.Server.cs`
- `VS/Server/Server/Sync/Lockstep/Room.cs`
- `VS/Server/Server/Sync/Lockstep/RoomsComponent.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/Message/Login.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/Message/MessageCode.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/SessionComponent.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/ExampleSession.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/MessageHelper/MessageSerializer.cs`
- `VS/Server/SessionTests`

阶段四已经改过：

- `Unity/Framework/Assets/Examples/Runtime/Player/Player.cs`
- `Unity/Framework/Assets/Examples/Runtime/UI/LoginUI.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/SessionComponent.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/PingComponent.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/ClientConnection.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/ReconnectPolicy.cs`
- `Unity/Framework/Assets/Examples/Runtime/EntitySystemUpdater.cs`
- `Unity/Framework/Assets/Contents/Languages/Language_zh-cn.txt`

阶段五已经改过：

- `Unity/Framework/Assets/Examples/Runtime/Net/Message/MessageCode.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/Message/Lockstep.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/Message/Lobby.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/MessageHandler/LockstepHandler.Client.cs`
- `Unity/Framework/Assets/Examples/Runtime/Net/MessageHandler/LobbyHandler.Client.cs`
- `Unity/Framework/Assets/Examples/Runtime/Sync/Lockstep/RoomManager.cs`
- `Unity/Framework/Assets/Examples/Runtime/Sync/StateSync/Lobby.cs`
- `VS/Server/Server/Sync/Lockstep/Room.cs`
- `VS/Server/Server/Sync/StateSync/Lobby.cs`
- `VS/Server/Server/MessageHandler/ReconnectHandler.Server.cs`

阶段六、七：`GameDatabase`、`ChatManager`、`ChatComponent`、`ChatHandler`。不新增不存在的业务模块。聊天游标补缺放在这里。

阶段八：在改名、发聊天等已有写操作上加 RequestId 和服务器结果缓存。缓存放内存，进程重启后失效并返回可识别错误，不假装文件里有幂等日志。

不改：`Network/Kcp`、`Network/Udp`、`Netcode`、`Platformer`、`Web`。

## 风险

- 消息类仍是共享源文件。服务器与客户端必须一起改。`PingComponent`、`SessionComponent`、`ExampleSession` 已拆开：公共逻辑在 `SilenceTimer`、`SessionComponentBase`、`ExampleSessionBase`，客户端实现留在 Unity 工程，服务器实现在 `VS/Server/Server/Player`。
- 断线不销毁 Player 会改变锁步房间和大厅的离开时机。保留期内不离开；到期、踢人或 `CloseAll` 才离开。对局中的到期清理使用 `RemovePlayer(player, force: true)`。还没有房间成员保留的自动化集成测试。
- 顶号与重连同时发生时，必须以先完成的主线程登录结果为准。
- 聊天整表写文件已有，重连补消息不应改写入格式。
- 明文密码已在 `accounts.txt`。本次不改密码存储。

## 已完成阶段

- 阶段一：工程分析与本文档。
- 阶段二：TCP 连接超时、关闭只处理一次、TCP 关闭日志改为 Debug、Ping 静默心跳。KCP、UDP、帧格式未改。
- 阶段三：服务器 `LoginSession`、断线保留 Player、重连 token 轮换和重放拒绝、连接代次隔离。
- 阶段四：客户端保存重连 token，断线后按 1、2、4、8、10、15 秒退避重连，总期限 120 秒，抖动 0～20%。踢人、会话失效和超时回登录。重连成功先恢复连接、时间和 `PlayerData`。
- 阶段五：重连成功后、重连响应之前，服务器推送房间快照和大厅快照。客户端覆盖本地房间成员；人在大厅时按服务器位置重建单位。对局中的锁步连接断开时，用已有 `C2S_EnterGame` 取 `GameData` 追帧。没有增量事件，没有版本确认。

## 未完成

- 阶段六至阶段十未开始。
- 聊天游标补缺、幂等，均未实现。
- 进程重启后仍进登录界面，不会用上次留下的重连 token 自动重连。点登录会清掉这份 token，再走普通登录。
- 同一 `TCPService` 上仍允许多条 Connect。这是为了保留登录连接和锁步连接。

## 已知问题

- 登录 token 仍用 MD5。账号密码重新登录会踢掉保留中的玩家并新建 Player。
- 进程内断线会发送 `C2S_Reconnect`。进程被杀掉之后，这次启动不会自动重连。
- 重连过程中的普通业务消息直接丢弃，不排队。房间快照发现对局还在、并且锁步连接已经没了，才会重新连接锁步地址。
- 重连 token 写在和登录 token 相同的本地设置里，链路和本地都是明文。
- TCP 无 TLS。重连 token 下发时链路仍是明文。
- 聊天历史按“某个 uid 之前的 10 条”拉取，断线期间的新消息没有补发协议。
- 重连快照是当前全量，不补断线期间错过的增量。聊天仍没有补发。
- 已作废重连 token 的记录超过 1024 条时会清空，之后这些 token 会变成无效而不是踢人或过期。
- 本机对外 TCP 握手会被立刻接受，连接超时的真实黑盒路径没有在这台机器上跑到。超时判断函数已单测，超时检查挂在 `TCPService.Update`。
- 没有进入 Play Mode 跑登录、断线和重连。

## 编译和测试

- 2026-11-03：`dotnet build VS/Server/Server/Server.csproj -c Debug` 通过，0 警告 0 错误。
- 2026-11-03：`dotnet run --project VS/Server/TcpTests/TcpTests.csproj -c Debug` 通过。覆盖静默计时、半包、粘包、非法长度、本机 TCP 收发和关闭、连接超时判断。
- 2026-11-03：`dotnet run --project VS/Server/SessionTests/SessionTests.csproj -c Debug` 通过。覆盖 token 轮换、重放、无效 token、保留时间、踢人、连接代次判断。
- 2026-11-05：`dotnet build VS/Server/Server/Server.csproj -c Debug` 通过，0 警告 0 错误。
- 2026-11-05：`dotnet run --project VS/Server/SessionTests/SessionTests.csproj -c Debug` 通过。新增重连间隔和状态切换检查。
- 2026-11-05：Unity 2022.3.35f1 已编译客户端脚本，控制台没有 `error CS`。没有进入 Play Mode。`ClientConnection.cs` 有一条资源库时间戳警告，不是编译错误。
- 2026-11-05：阶段五后再次 `dotnet build VS/Server/Server/Server.csproj -c Debug`，0 警告 0 错误。`SessionTests` 仍通过。Unity 再次编译，没有 `error CS`。没有进入 Play Mode。
- 未做 Wi-Fi 切换、进程崩溃、双连接抢同一个 Session 和多客户端压力测试。

## 已确认的技术决策

来自需求，并按代码收紧：

- 只改 TCP。
- 不新增第三方包。
- 不改 JSON 文件存储。
- 服务器权威。客户端不上传本地状态覆盖服务器。
- Connection、可保留登录会话、Player 分离。现有 `Session` 类保持为连接端点。
- 重连 token 与登录 token 分离。
- 先应用数据，再推进本地游标。
- 模块同步失败不因此关闭 TCP。
- 每个阶段结束后等待确认再进入下一阶段。
- 所有代码修改只能在 `NetworkReconnect` 分支进行。每次修改前用 `git branch --show-current` 确认。不是该分支时不改文件，也不自行切换分支，只提示开发者切换。规则文件：`.cursor/rules/network-reconnect-branch.mdc`。

## EntityComponent 修改记录

日期：2026-11-06。范围是 `Unity/Framework/Assets/Framework/Scripts/EntityComponent`。这次只改实体组件的生命周期和帧更新，不改网络协议。没有跑 Unity 编译，没有进入 Play Mode。

改过的文件：

- `Unity/Framework/Assets/Framework/Scripts/EntityComponent/Entity.cs`
- `Unity/Framework/Assets/Framework/Scripts/EntityComponent/EntitySystem.cs`
- `Unity/Framework/Assets/Framework/Scripts/EntityComponent/ComponentBase.cs`
- `Unity/Framework/Assets/Framework/Scripts/EntityComponent/ObjectID.cs`
- `Unity/Framework/Assets/Framework/Scripts/EntityComponent/IEntityOwner.cs`

帧更新：

- `EntitySystem` 持有三份 `TickScheduler`：`updateTicks`、`lateTicks`、`fixedTicks`。
- 组件 `Enable` 成功后，按 `IUpdateSystem`、`ILateUpdateSystem`、`IFixedUpdateSystem` 把 `instanceId` 登记进对应名单。`Disable` 和组件销毁时从三份名单移除。
- `TickScheduler` 用 `ids` 保存遍历顺序，用 `slots` 记录 id 到下标。同一个 id 只有一个下标。
- 帧外移除时和列表末尾交换后删除。帧内移除不改列表，把下标按位取反当作废；同一帧再次加入则还原原来的下标。
- `Tick` 开始时记下 `ids.Count`。本帧只执行这些 id。遍历期间新加入的排在末尾，下一帧才执行。
- 下标和当前位置不一致就跳过。组件已禁用、实体未激活或实体已销毁时从名单移除。
- 同一阶段重入 `Tick` 只打错误日志并返回。回调抛异常时不丢弃尚未执行的 id。只有出现作废项才在 `finally` 里压缩列表。

激活：

- `SetActive` 写入 `activeSelf` 后调用 `Active`。目标状态由自己的 `activeSelf` 和父节点的 `active` 决定。
- 回调里再次 `SetActive` 或 `SetParent` 时，本轮结束后重新结算，最多 8 轮。
- `Activating`、`Deactivating` 在 `finally` 里恢复成 `Activated`、`Deactivated`。回调抛异常不会把实体卡在切换中。
- 父节点正在切换显隐时，`SetParent` 会改父子关系。
- 单个组件或子节点回调抛异常时，其余对象继续处理。第一份异常在本轮结束后抛出。

销毁：

- `Destroy(Entity)` 先把 `activeSelf` 置为 false 并关闭这棵子树，再标记 `Destroying`。
- `DestroyChildren` 和 `DestroyComponents` 各调用一次。循环内部对每个对象 `try/catch`，异常用 `Log.Exception` 记下，然后继续销毁后面的对象。
- `finally` 始终把实体从 `allEntities` 移除、从父节点摘掉，并标记 `Destroyed`。
- 组件的 `OnDisable` 或 `OnDestroy` 抛出后，仍会移出更新名单和 `allComponents`。
- 正在销毁或已经销毁的实体上，`SetActive`、`SetParent`、`AddComponent` 拒绝并打错误日志。组件的 `SetEnable` 同样拒绝。这些异常不向外抛给 `Destroy` 的调用方。

查找、编号和查询：

- `EntitySystem.Find` 在路径只有一段时返回同名根节点。同名根有多个时，子路径没有命中就继续找下一个根。
- `Entity.Find` 遇到空路径返回 null。
- `ObjectID.Next` 返回 `long`。计数器私有，跳过 0。
- `GetComponents`、`GetChildren` 先清空调用方传入的列表。
- `ComponentBase.name` 在实体已经销毁时不再访问空实体。`GetEntityParent` 在没有实体时返回 null。

## 后续计划

等待确认阶段五。确认后再做阶段六：聊天游标补缺，不新增项目里不存在的业务模块。
