using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Currencies.Dto
{
    public class CurrencyDto
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Symbol { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool? Active { get; set; }
    }
}
