using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Skogen
{
    internal class Animals
    {
        public string Name { get; set; }
        public bool Nocturnal { get; set; }
        public string Movement { get; set; }
        public string DayActivity { get; set; } 
        public string NightActivity { get; set; }

        public Animals(string name, bool nocturnal, string movement, string dayActivity, string nightActivity)
        {
            Name = name;
            Nocturnal = nocturnal;
            Movement = movement;
            DayActivity = dayActivity;
            NightActivity = nightActivity;
        }
    }
}
