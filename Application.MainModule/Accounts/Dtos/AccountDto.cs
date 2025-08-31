using Domain.MainModule.Entities.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Accounts.Dtos
{
    public class AccountDto
    {
        public int? Id { get; set; }
        public decimal Credit { get; set; }
        public string? Currency { get; set; }
        public int CurrencyId { get; set; }
        public string Metadata { get; set; }
        public int BranchId { get; set; }
    }
}
