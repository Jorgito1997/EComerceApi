using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? DNI { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string PhonePrefix { get; set; } = "+53";
        public string? PhoneNumber { get; set; }
        public bool Active { get; set; } = true;
    }
}
