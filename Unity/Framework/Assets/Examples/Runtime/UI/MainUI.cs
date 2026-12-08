using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Examples.Lockstep;
using Framework.Core;
using UnityEngine;
using Framework.Core.Extension;
using Framework.Logger;
using UnityEngine.Profiling;
using Framework.Core.Game;
using Framework.Pool;
using UnityEngine.InputSystem;

namespace Examples
{
    public class MainUI : UIBase
    {
        private GameObject root;
        private XLocTextMeshProUGUI content;
        public XButton saveBtn;
        public XButton loadBtn;
        private XRawImage rawImage;

        public XImage image0;
        public XImage image1;
        public XImage image2;

        public XRawImage rawImage0;
        public XRawImage rawImage1;
        public XRawImage rawImage2;

        public XButton button0;
        public XButton button1;
        public XButton button2;
        public XButton button3;
        public XTextMeshProUGUI frameTxt;

        public XButton settingBtn;
        public XButton playBtn;
        public XButton battleBtn;
        public XButton lockstepBtn;
        public XButton stateSyncBtn;
        public XButton downloadBtn;
        public XButton abilityBtn;
        public XButton quadTreeBtn;
        public XButton netcodeBtn;
        public XButton gpuDrivenBtn;
        public XButton chatBtn;
        public XButton scrollListDemoBtn;
        public XButton nativeTestBtn;
        
        public TypeWriter typeWriter;
        public XTextMeshProUGUI timerTxt;
        public XTextMeshProUGUI timeTxt;
        public XTextMeshProUGUI xTextPro;
        public Animation anim;

        public ModelImage modelImage;
        
        [Space]
        public int time = 3400;

        private CaptureOperation capture;
        private readonly List<ReusableObjectOperation> ops = new List<ReusableObjectOperation>();
        private TimerHandle timerHandle;

        protected override void OnAwake()
        {
            GlobalEvent.Subscribe<ExampleHideMainUIEvent>(OnHideMainUI);
            GlobalEvent.Subscribe<ExampleShowMainUIEvent>(OnShowMainUI);
        }

        private void OnHideMainUI(in ExampleHideMainUIEvent arg)
        {
            root.SetActive(false);
        }
        
        private void OnShowMainUI(in ExampleShowMainUIEvent arg)
        {
            root.SetActive(true);
            
            if (arg.playOpenAnim)
            {
                PlayOpenAnim();
            }
        }

        protected override void OnInit()
        {
            root = transform.Find("Root").gameObject;
            content = transform.Find("Root/LeftPanel/LocText").GetComponent<XLocTextMeshProUGUI>();
            rawImage = transform.Find("Image").GetComponent<XRawImage>();

            button0 = transform.Find("Root/LeftPanel/Button").GetComponent<XButton>();
            button0.AddListenerAsync(async () =>
            {
                Log.DebugFormat("start frame Button (1) 1: {0}", frame);
                var temp = GameContext.pool.GetObject("Prefabs/Reusables/Image2.prefab", args: new Vector3(-300, 0, 0));
                ops.Add(temp);
                await temp;
                Log.DebugFormat("end frame Button (1) 2: {0} {1}", frame, temp.reusable.name);
            });

            button1 = transform.Find("Root/LeftPanel/Button (1)").GetComponent<XButton>();
            button1.AddListener(() =>
            {
                if (ops.Count > 0)
                {
                    var temp = ops[0];
                    ops.RemoveAt(0);
                    GameContext.pool.ReleaseObject(temp);
                }
            });
            
            // button2 = transform.Find("Root/Button (2)").GetComponent<XButton>();
            // button2.AddListenerAsync(async () =>
            // {
            //     Log.Debug($"start frame Button (2) 1: {frame}");
            //     var keeper = GameContext.pool.GetObject("Prefabs/Reusables/Image2.prefab", args: new Vector3(-300, 0, 0));
            //     await keeper;
            //     Log.Debug($"end frame Button (2) 2: {frame} {keeper.reusable.name}");
            // });
            
            button3 = transform.Find("Root/RightPanel/Button (3)").GetComponent<XButton>();
            button3.AddListener(() =>
            {
                GameContext.pool.ClearObjectPool("Prefabs/Reusables/Image2.prefab");
                ops.Clear();
            });

            transform.Find("Root/RightPanel/Button (4)").GetComponent<XButton>().AddListenerAsync(async () =>
            {
                num++;
                switch (num)
                {
                    case 1:
                    {
                        Log.DebugFormat("start frame: {0}", frame);
                        await rawImage2.LoadTexture($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png", isWebAsset:true);
                        Log.DebugFormat("end frame: {0}", frame);
                    }
                        break;
                    case 2:
                    {
                        await image2.LoadSprite($"{PathUtility.ServerPath}/Files/Images/20_thumbnail.png", isWebAsset:true);
                    }
                        break;
                    case 3:
                    {
                        rawImage2.UnloadTexture();
                        image2.UnloadSprite();
                    }
                        break;
                    default:
                    {
                    }
                        break;
                }

                //await UniTask.NextFrame();
            });
            
            transform.Find("Root/RightPanel/postEffectBtn").GetComponent<XButton>().AddListener(() => GameContext.ui.OpenUI(UIType.PostEffect));

            //rawImage.LoadTexture("Textures/BackGround/2").Forget();
            timerHandle = GameContext.timer.AddTimer(TimerCall1, 0, 1);
            //GameContext.timer.AddTimer(TimerCall2, 0.5f, 1);

            settingBtn.AddListener(() => GameContext.ui.OpenUI(UIType.Setting));
            playBtn.AddListener(() => GameContext.ui.OpenUI(UIType.Video, "Videos/Dota 2.mp4"));
            battleBtn.AddListener(() => GameContext.procedure.Change<NightForestProcedure>());
            netcodeBtn.AddListener(() => GameContext.ui.OpenUI(UIType.NetcodeSelect));
            lockstepBtn.AddListener(() =>
            {
                if (RoomManager.Instance.hasRoom)
                {
                    GameContext.ui.OpenUI(UIType.Room);
                }
                else
                {
                    GameContext.ui.OpenUI(UIType.RoomModeSelect);
                }
            });
            
            stateSyncBtn.AddListener(() =>
            {
                if (Player.current.session.isEmpty)
                {
                    FloatingTextUI.ShowFloatingTextByKey("Server_not_connect");
                    return;
                }
                
                LobbyProcedure.EnterLobby().Forget();
            });
            
            chatBtn.AddListener(() =>
            {
                if (Player.current.session.isEmpty)
                {
                    FloatingTextUI.ShowFloatingTextByKey("Server_not_connect");
                    return;
                }
                
                GameContext.ui.OpenUI(UIType.Chat);
            });
            
            scrollListDemoBtn.AddListener(() => GameContext.ui.OpenUI(UIType.ScrollListDemo));

            nativeTestBtn = transform.Find("Root/RightPanel/nativeTestBtn").GetComponent<XButton>();
            nativeTestBtn.AddListener(() =>
            {
                GameContext.sdk.SendUnityMessage(SDKType.NativeTest, "open native test", msg =>
                {
                    FloatingTextUI.ShowFloatingText(msg);
                    Log.DebugFormat("[NativeTest] Unity received: {0}", msg);
                });
            });

            downloadBtn.AddListener(() => GameContext.ui.OpenUI(UIType.Download));
            abilityBtn.AddListener(() => GameContext.procedure.Change<BattleProcedure>());
            quadTreeBtn.AddListener(() => GameContext.procedure.Change<QuadTreeProcedure>());
            gpuDrivenBtn.AddListener(() => GameContext.procedure.Change<GPUDrivenProcedure>());
            saveBtn.AddListener(() => StartCoroutine(Save()));
            loadBtn.AddListener(() => StartCoroutine(Load()));
            image0.transform.DOLocalMoveX(420, 1);

            var config = GameContext.config.Get<TestConfig>(1);
            Log.Debug(config);

            image0.LoadSprite("Sprites/Login/apple.png");

            typeWriter.Play(GameContext.localization.Get("TestText"));

            LoadMainSheet();

            xTextPro.LoadFont("Fonts/simkai/simkai SDF.asset");
            xTextPro.LoadMaterial("Fonts/simkai/simkai Atlas Material Underlay.mat");
            
            modelImage.LoadModel("Prefabs/Model/Cube.prefab");
        }

        public override async UniTask OnInitAsync()
        {
            await rawImage.LoadTexture("Textures/Background/3.jpg");
        }

        protected override void OnShow()
        {
            PlayOpenAnim();
        }

        private void PlayOpenAnim()
        {
            anim.Play("MainOpen");
        }

        private void LoadMainSheet()
        {
            var sheet = transform.Find("Root/LeftPanel/Sheet0");
            var sheet0 = sheet.Find("0/MainSheet0").GetComponent<XImage>();
            sheet0.LoadSprite("Sprites/Main0/MainSheet0.png", "MainSheet0");
            var sheet1 = sheet.Find("1");
            for (var i = 0; i < sheet1.childCount; i++)
            {
                var img = sheet1.GetChild(i).GetComponent<XImage>();
                img.LoadSprite("Sprites/Main0/MainSheet1.png", img.name);
            }
            
            sheet = transform.Find("Root/RightPanel/Sheet1");
            for (var i = 0; i < sheet.childCount; i++)
            {
                var img = sheet.GetChild(i).GetComponent<XImage>();
                img.LoadSprite($"Sprites/Main1/{img.name}.png");
            }
        }

        private IEnumerator Save()
        {
            var tc = new TestClass
            {
                a = 1,
                b = true,
                s = "ssaafjiew"
            };

            Log.DebugFormat("s:{0}", frame);
            yield return GameContext.file.SaveAsync("test.txt", tc);
            Log.DebugFormat("e:{0}", frame);
        }

        private IEnumerator Load()
        {
            Log.DebugFormat("s:{0}", frame);

            var tc = GameContext.file.LoadAsync<TestClass>("test.txt");
            yield return tc;
            
            Log.DebugFormat("e:{0}", frame);
            Log.Debug(tc.GetValue());
        }

        private void TimerCall1()
        {
            Profiler.BeginSample("timer call1");
            timerTxt.text = TimeUtility.GetDisplayTime(time);
            time -= 1;
            
            Profiler.EndSample();
        }

        private static void TimerCall2()
        {
            Log.ErrorFormat("time call2: {0:F2}", Time.unscaledTime);
        }

        public override void AcceptMessage(int from, object arg)
        {
            Log.DebugFormat("{0}--{1}", from, arg);
        }

        public void Capture()
        {
            if (capture == null)
            {
                capture = CameraManager.Instance.Capture(CameraType.Scene, SampleMethod.PerFrame);
                capture.onComplete += _ =>
                {
                    rawImage0.texture = capture.rtHandle.rt;
                };
            }
        }

        private int num;
        private int frame;

        private void Update()
        {
            frame += 1;

            if (ExampleInput.KeyPressed(Key.Q))
            {
                image0.UnloadSprite();
            }
            
            if (ExampleInput.KeyPressed(Key.U))
            {
                Assets.current.UnloadUnusedAssets();
            }

            //frameTxt.text = StringUtility.ToString(frame);
            
            using var builder = StringBuilderEx.Get();
            builder.AppendLine(Network.current.netTime.dateTime.ToString("yyyy/MM/dd HH:mm:ss.ff"));
            builder.Append((int)(Network.current.netTime.ping * 1000));
            builder.Append("ms");
            
            timeTxt.text = builder.ToString();
        }

        protected override void OnClose()
        {
            if (capture != null)
            {
                capture.Dispose();
                capture = null;
            }
            
            GameContext.timer.RemoveTimer(timerHandle);
            //GameContext.timer.RemoveTimer(TimerCall2);
            base.OnClose();
        }

        private void OnDestroy()
        {
            GlobalEvent.Unsubscribe<ExampleHideMainUIEvent>(OnHideMainUI);
            GlobalEvent.Unsubscribe<ExampleShowMainUIEvent>(OnShowMainUI);
        }
    }
    
    [CustomUIOperation(id = (int)UIType.Main)]
    public class MainUIOperation : ExampleUIOperation
    {
        public MainUIOperation(UIConfig config) : base(config)
        {
        }

        protected override void Start()
        {
            Log.DebugFormat("MainUIOperation Start");
            base.Start();
        }
    }
}
