using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Configuration
{
    public class Configuration
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public ConfigurationType Type { get; set; }
        public string TypeOf { get; set; }
        public string Description { get; set; }
        public bool IsEncrypted { get; set; } = false;
        //public string OrderPrefix { get; set; }
        //public int OrderConsecutive { get; set; }
    }
}
