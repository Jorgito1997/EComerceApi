using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Warehouses.Dtos
{
    public class WarehouseProductDto
    {
        public int Id { get; set; }
        public string Category { get; set; }
        public int CategoryId { get; set; }
        public decimal Cost { get; set; } // Valor de compra
        public decimal Price { get; set; } = 0; // Precio de venta  
        public string CostCurrency { get; set; }
        public int CostCurrencyId { get; set; }
        public string PriceCurrency { get; set; }
        public int PriceCurrencyId { get; set; }
        public string Image { get; set; }
        public int ModelId { get; set; }
        public string Model { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public int Quantity { get; set; }
        public string Trademark { get; set; }
        public int TrademarkId { get; set; }
        public int ProviderId { get; set; }
    }
}
