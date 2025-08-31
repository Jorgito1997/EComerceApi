using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Providers.Dtos
{
    public class ProviderDto
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; } 
        public string Email { get; set; } 
        public string Factory { get; set; }
        public string WebSite { get; set; }
        public string Info { get; set; }
    }
}
