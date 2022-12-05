// using System.IO;
// using UnityEngine.Networking;
//
// namespace Framework.Core
// {
//     public class DownloadHandlerAgent : DownloadHandlerScript
//     {
//         private readonly FileStream stream;
//
//         public DownloadHandlerAgent(FileStream stream, int bufferSize = 1024 * 512) : base(new byte[bufferSize])
//         {
//             this.stream = stream;
//         }
//
//         protected override bool ReceiveData(byte[] buffer, int length)
//         {
//             stream.Write(buffer, 0, length);
//             return true;
//         }
//
//         // protected override void CompleteContent()
//         // {
//         //     stream.Seek(0, SeekOrigin.Begin);
//         // }
//     }
// }