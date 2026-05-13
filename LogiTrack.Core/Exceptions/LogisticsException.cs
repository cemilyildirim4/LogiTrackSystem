using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogiTrack.Core.Exceptions
{
    public class LogisticsException : Exception
    {
        public LogisticsException(string message) : base(message) { }
    }
}
