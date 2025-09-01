using Cysharp.Diagnostics;
using System.Diagnostics;
using System.IO;
using System.Net.NetworkInformation;
using System.Text.Json.Serialization;

namespace DynamoBiyori.Models.DynamoDB
{
    public class LocalDynamoDb
    {
        public event EventHandler? Launched = delegate { };
        public delegate void StandardErrorEventHandler(object sender, StandardErrorEventArgs e);
        public delegate void StandardOutputEventHandler(object sender, StandardOutputEventArgs e);
        public event StandardErrorEventHandler StandardError = delegate { };
        public event StandardOutputEventHandler StandardOutput = delegate { };

        [JsonPropertyName("port")]
        [JsonInclude]
        public int Port { get; private set; } = 8000;

        [JsonPropertyName("jar_file_path")]
        [JsonInclude]
        public string JarFilePath { get; private set; } = null!;

        [JsonPropertyName("share_db")]
        [JsonInclude]
        public bool ShareDb { get; private set; } = true;


        [JsonPropertyName("timeout_sec")]
        [JsonInclude]
        public int TimeoutSec { get; private set; } = 10;

        public void KillLocalDynamoDbProcess()
        {
            if(this.LocalDbProcess != null && !this.LocalDbProcess.HasExited)
            {
                this.LocalDbProcess.Kill(entireProcessTree: true);
                this.LocalDbProcess.WaitForExit(3000);
            }
        }

        public bool IsLaunched()
        {
            var ipProperties = IPGlobalProperties.GetIPGlobalProperties();
            var tcpListeners = ipProperties.GetActiveTcpListeners();
            return tcpListeners.Any(ep => ep.Port == this.Port);
        }

        private Process? LocalDbProcess { get; set; }

        public async Task LaunchLocalDynamoDbAsync()
        {
            if (IsLaunched())
            {
                return;
            }

            if (!File.Exists(this.JarFilePath))
            {
                throw new FileNotFoundException("DynamoDB Local jar file not found.", this.JarFilePath);
            }

            var args = $"-Djava.library.path=./DynamoDBLocal_lib -jar \"{System.IO.Path.GetFileName(this.JarFilePath)}\" -port {this.Port}";
            if (this.ShareDb)
            {
                args += $" -sharedDb";
            }
            var ps = new System.Diagnostics.ProcessStartInfo()
            {
                FileName = "java",
                Arguments = args,
                CreateNoWindow = true,
                UseShellExecute = false,
                WorkingDirectory = System.IO.Path.GetDirectoryName(this.JarFilePath),
                RedirectStandardError = true,
                RedirectStandardOutput = true,
            };

            this.LocalDbProcess = new Process();
            this.LocalDbProcess.ErrorDataReceived += (sender, e) =>
            {
               if(e.Data != null)
                {
                    StandardError(this, new StandardErrorEventArgs(e.Data));
                }
            };
            this.LocalDbProcess.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    StandardOutput(this, new StandardOutputEventArgs(e.Data));
                }
            };

            this.LocalDbProcess.StartInfo = ps;

            var waitPortTask = Task.Run(async () =>
            {
                var timeout = TimeSpan.FromSeconds(this.TimeoutSec);
                var sw = System.Diagnostics.Stopwatch.StartNew();

                while (sw.Elapsed < timeout)
                {
                    if (IsLaunched())
                    {
                        return;
                    }

                    await Task.Delay(200);
                }

                throw new TimeoutException("Timed out waiting for DynamoDB Local to start.");
            });

            this.LocalDbProcess.Start();
            await waitPortTask;
        }
    }
}
