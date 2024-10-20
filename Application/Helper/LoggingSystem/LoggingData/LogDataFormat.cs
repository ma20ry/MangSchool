using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Helper.LoggingSystem.LoggingData
{
    public  class LogDataFormat
    {
        public bool success { get; set; } = true;
        public string message { get; set; }
        public object Data { get; set; }
        public string Endpoint { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public int userId { get; set; } = 1;

    }
}
