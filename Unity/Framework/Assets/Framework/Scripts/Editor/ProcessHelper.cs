using System;
using System.Diagnostics;
using System.Text;
using Framework.Core;

namespace Framework.Editor
{
    public static class ProcessHelper
    {
        public static string Run(string fileName, string arguments = "", string directory = "", bool useShell = true, bool waitForExit = true)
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

            string returnOutput = null;
            if (useShell)
            {
                process.Start();
                if (waitForExit)
                {
                    process.WaitForExit();
                    process.Close();
                }
            }
            else
            {
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardInput = true;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;

                var outputBuilder = new StringBuilder();
                process.OutputDataReceived += (_, received) =>
                {
                    var data = received.Data;
                    if (!string.IsNullOrEmpty(data))
                    {
                        if (outputBuilder.Length > 0)
                        {
                            outputBuilder.AppendFormat("\n{0}", data);

                        }
                        else
                        {
                            outputBuilder.Append(data);
                        }
                    }
                };

                var errorBuilder = new StringBuilder();
                process.ErrorDataReceived += (_, received) =>
                {
                    var data = received.Data;
                    if (!string.IsNullOrEmpty(data))
                    {
                        if (errorBuilder.Length > 0)
                        {
                            errorBuilder.AppendFormat("\n{0}", data);
                        }
                        else
                        {
                            errorBuilder.Append(data);
                        }
                    }
                };

                process.Start();
                process.StandardInput.Close();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                process.WaitForExit();

                var exitCode = process.ExitCode;
                process.Close();

                var output = outputBuilder.ToString();
                var error = errorBuilder.ToString();
                if (!string.IsNullOrEmpty(output) && !string.IsNullOrEmpty(error))
                {
                    returnOutput = $"{output}\n{error}";
                }
                else if (!string.IsNullOrEmpty(output))
                {
                    returnOutput = output;
                }
                else if (!string.IsNullOrEmpty(error))
                {
                    returnOutput = error;
                }

                if (exitCode != 0)
                {
                    throw new Exception(returnOutput);
                }

#if UNITY_EDITOR
                if (returnOutput != null)
                {
                    UnityEngine.Debug.Log(StringUtility.Format("Run process:{0} {1}\nresult:{2}", fileName, arguments, returnOutput));
                }
#endif
            }

            return returnOutput;
        }

        public static string RunWithCmd(string fileName, string arguments = "", string directory = ".")
        {
            return Run("cmd.exe", $"/k {fileName} {arguments}", directory, false);
        }
    }
}
