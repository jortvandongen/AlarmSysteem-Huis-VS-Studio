using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Alarm
{
    public class Sensor
    {
        public string Name { get; set; }
        public string Status { get; set; }

        public Sensor(string name, string status)
        {
            Name = name;
            Status = status;
        }
    }
}
