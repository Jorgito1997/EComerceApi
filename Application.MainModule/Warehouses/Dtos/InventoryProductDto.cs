using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Warehouses.Dtos
{
    public class InventoryProductDto
    {
        public int ProductId { get; set; }
        public string Trademark { get; set; }
        public string Model { get; set; }
        public string Category { get; set; }
        public int Count { get; set; }
        public int WarehouseId { get; set; }
        public int ProviderId { get; set; }
        public string Provider { get; set; }
        public decimal Cost { get; set; }
        public decimal Price { get; set; }
        public string PriceCurrency { get; set; }
        public int PriceCurrencyId { get; set; }
        public decimal Profit { get; set; }
        public decimal WorkerProfit { get; set; }

    }
}
