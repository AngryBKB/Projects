using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using Framework.Logger;
using Framework.Network;

namespace Examples
{
    internal class Program
    {
        private const string test_text1 = "此刻，我正坐在窗边写这段文字，用来测试网络的传输质量和稳定性。" +
                                         "窗外的梧桐叶已经黄了大半，偶尔有风吹过，叶片便打着旋儿落下来，铺了薄薄的一层在青石板上。" +
                                         "远处传来几声鸟鸣，清脆又有些寂寥，是秋天特有的声音。" +
                                         "我想把这些都写进去，让这段测试文本不只是冰冷的字符，也带一点温度和画面感。" +
                                         "\n\n网络测试通常需要包含中英文、标点符号、数字以及特殊字符，这样才能全面检验编码和解码的兼容性。" +
                                         "比如这一段：Hello, world! 1234567890 ~!@#$%^&*()_+{}|:\"<>?。" +
                                         "不同的设备、不同的浏览器、不同的操作系统，在处理这些字符时可能会产生细微的差异，而这些差异恰恰是测试时需要重点关注的地方。" +
                                         "\n\n文字继续往下写，字数逐渐接近五百。据说五百字是一个比较理想的测试长度，既不会太短导致采样不足，也不会太长造成不必要的资源消耗。" +
                                         "在信息时代，每一字节的传输都依赖无数网络设备的协同工作，从本地的路由器到运营商的基站，再到跨洋光缆和云服务器，它们共同编织成这张看不见的大网。" +
                                         "而我们日常的每一次点击、每一次刷新，都是在这张网上留下细小的震颤。\n\n窗外的云移动得很慢，像是不着急去哪里。" +
                                         "这段文字也即将收尾，刚好五百字，不多不少。希望它能顺利抵达目的地，完整、准确，带着秋天午后的这点闲散气息，完成它作为测试样本的使命。";

        private const string test_text2 = "我坐在书桌前写下这些文字，窗外的天色渐渐暗下来，深秋的风把最后几片梧桐叶吹得哗哗作响。" +
                                          "电脑屏幕上，光标安静地闪烁着，等待这一千个字符逐一流过网线、穿过交换机、越过基站，最终抵达某个未知的服务器。" +
                                          "我不知道这段文本会经由哪条路径传输——或许是地下的光缆，或许是头顶经过的通信卫星，又或许是海底那些沉睡在太平洋深处的光纤。" +
                                          "网络测试就是这样，它把文字拆解成无数个数据包，像把一整封信撕成碎片扔进风里，然后在另一端重新拼接起来。" +
                                          "如果一切顺利，你看到的这段话应当是完整而连贯的，每一个标点都待在它该在的位置。" +
                                          "\n\n为了全面检测字符编码与传输的稳定性，这里加入必要的测试用例：中英文混杂是常见的场景，" +
                                          "例如“今天的网络延迟大约是47ms，丢包率0.1%”，或者“Please verify that UTF-8 encoding works correctly: 你好，世界！”特殊字符同样不可忽略：~!@#$%^&*()_+{}|:”<>?，。——；【】、《》……" +
                                          "这些符号在不同操作系统、不同浏览器中的呈现效果可能存在细微差异，而测试的意义就在于发现那些不易察觉的裂缝。" +
                                          "数字也是测试的重要组成部分：2023-10-27，星期四，下午15:08:22，气温19℃，湿度65%——这些结构化的信息可以检验字符流的有序传递。" +
                                          "\n\n文字继续生长，像藤蔓爬满文档的空白。五百字已经过去，现在正朝着八百字的方向延伸。" +
                                          "我想到网络测试的另一个隐秘维度：不仅是技术层面的连通性，更是人与世界之间的连通。" +
                                          "此刻我写下这些看似无意义的句子，但远方某个人可能正通过这段文字判断一条链路是否通畅、一个系统是否稳定、一段程序是否健硕。" +
                                          "测试文本是没有体温的，但它所验证的网络却承载着无数有体温的事物——视频通话里母亲的笑容，急诊室传来的电子病历，深夜两点朋友发来的那首刚发现的旧歌。" +
                                          "如果网络是一张巨大的网，那么每一次测试都是在轻轻拉扯某个网结，确认它没有松动。" +
                                          "\n\n窗外的路灯亮了，橘黄色的光透过玻璃落在键盘上。" +
                                          "我想起博尔赫斯那句关于地图的隐喻——帝国的绘图师绘制了一幅与国土等大的地图，最终却被风雨侵蚀，沦为碎片。" +
                                          "网络或许也在绘制另一张地图，无边无际，每一段测试文本都是这张地图上微小的坐标点。九百字了。我把手指从键盘上移开，光标还在等待。" +
                                          "窗外恰好有一群鸟飞过，不知道它们将去向何方，就像这段文字不知道将被传输到哪里。" +
                                          "但我希望它完整地抵达，带着秋天的凉意、路灯的暖黄，以及一千字刚刚好的重量。";
        
        private static Dictionary<string, string> test_texts = new Dictionary<string, string>()
        {
            { "t1", test_text1 },
            { "t2", test_text2 },
        };
        
        private static Session session;
        private static void Main()
        {
            MessageTypeHelper.Init();
            
            var thread = new Thread(Run);
            thread.Start();

            session = Game.instance.Connect(new IPEndPoint(IPAddress.Parse("127.0.0.1"), 7788));
            session.onConnect += OnConnect;

            while (true)
            {
                Thread.Sleep(10);
                
                if (Game.instance.exit)
                {
                    break;
                }

                Game.instance.Tick();
            }
        }

        private static async void OnConnect()
        {
            var c2s_login = new C2S_Login();
            c2s_login.account = "abc";
            c2s_login.password = "123";
            
            _ = await session.Call(c2s_login) as S2C_Login;
            Log.Debug("abc");
        }
        
        private static void Run()
        {
            while (true)
            {
                var line = Console.ReadLine();
                if (string.IsNullOrEmpty(line))
                {
                    continue;
                }
                
                if (line.ToLower() == "exit")
                {
                    Game.instance.Close();
                    break;
                }

                for (var i = 0; i < 20; i++)
                {
                    if (test_texts.TryGetValue(line, out var text))
                    {
                        line = text;
                    }
                    
                    var c2s_input = new C2S_Input();
                    c2s_input.input = line;
                    session.Call(c2s_input, response =>
                    {
                    
                    });
                }
            }          
        } 
    }
}