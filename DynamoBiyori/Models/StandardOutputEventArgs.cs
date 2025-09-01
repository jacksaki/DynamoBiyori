using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamoBiyori.Models
{
    public class StandardOutputEventArgs
    {
        public StandardOutputEventArgs(string message)
        {
            Message = message;
            DateTime = DateTime.UtcNow.ToLocalTime();
        }

        public string Message { get; }
        public DateTime DateTime { get; }
    }
}
