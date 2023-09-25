using System;
using System.Diagnostics;
using System.Text;

namespace Framework.Editor
{
    public class ProcessHelper
    {
        public static string Run(string fileName, string arguments = "", string directory = ".", bool useShell = true,
            int waitTime = 10000)
        {
            var process = new Process
            {
                StartInfo =
                {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = directory,
                    CreateNoWindow = true,
                }
            };

            var output = "";
            if (useShell)
            {
                process.Start();
            }
            else
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                var gbk = Encoding.GetEncoding("GBK");
                process.StartInfo.StandardOutputEncoding = gbk;
                process.StartInfo.StandardOutputEncoding = gbk;

                string _output = "", _error = "";
                process.OutputDataReceived += (_, received) => _output += $"{received.Data}\n";
                process.ErrorDataReceived += (_, received) => _error += $"{received.Data}\n";

                process.Start();
                process.StandardInput.Close();

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit(waitTime);

                var output_pre = $"{Environment.CurrentDirectory.Replace('/', '\\')}>";
                _output = _output.Replace(output_pre, "").Trim(' ', '\r', '\n');
                _error = _error.Replace(output_pre, "").Trim(' ', '\r', '\n');
                output = $"{_output}\n{_error}";

                if (process.ExitCode != 0 || !string.IsNullOrEmpty(_error))
                {
                    process.Close();
                    throw new Exception($"{output}\n");
                }

#if UNITY_EDITOR
                UnityEngine.Debug.Log(output);
                output = "";
#endif
            }

            process.Close();
            return output;
        }

        public static string RunWithCmd(string fileName, string arguments = "", string directory = ".")
        {
            return Run("cmd.exe", $"/k {fileName} {arguments}", directory, false);
        }
    }
}
