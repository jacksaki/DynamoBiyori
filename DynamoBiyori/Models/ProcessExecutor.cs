using Cysharp.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DynamoBiyori.Models
{
    internal class ProcessExecutor
    {
        public async Task ProcessStartAsync(System.Diagnostics.ProcessStartInfo pi)
        {
            var (_, stdOut, stdError) = ProcessX.GetDualAsyncEnumerable(pi);

            var consumeStdOut = Task.Run(async () =>
            {
                await foreach (var item in stdOut)
                {
                    // Console.WriteLine("STDOUT: " + item);
                }
            });

            var errorBuffered = new List<string>();
            var consumeStdError = Task.Run(async () =>
            {
                await foreach (var item in stdError)
                {
                    // Console.WriteLine("STDERROR: " + item);
                    errorBuffered.Add(item);
                }
            });

            try
            {
                await Task.WhenAll(consumeStdOut, consumeStdError);
            }
            catch (ProcessErrorException ex)
            {
                Console.WriteLine("ERROR, ExitCode: " + ex.ExitCode);
            }
        }
    }
}
