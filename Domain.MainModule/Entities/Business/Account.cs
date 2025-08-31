using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class Account 
    {
        public int Id { get; set; }
        public decimal Credit { get; set; }
        public Currency Currency { get; set; }
        public int CurrencyId { get; set; }
        public DateTime CreationDate { get; set; }
        public string Metadata { get; set; }
        public bool Active { get; set; } = true;
        public virtual int? BranchId { get; set; } = 0;
        public virtual Branch? Branch { get; set; } = null;
    }
}
