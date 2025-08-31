using Domain.MainModule.Entities.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int CategoryId { get; set; }
        public decimal Cost { get; set; } // Valor de compra
        public decimal Price { get; set; } = 0; // Precio de venta  
        public string CostCurrency { get; set; }
        public int CostCurrencyId { get; set; }
        public string PriceCurrency { get; set; }
        public int PriceCurrencyId { get; set; }
        public string Image { get; set; }
        //public int ProviderId { get; set; }
        //public string ProviderName { get; set; }
        public int ModelId { get; set; }
        public string Model { get; set; }
        public int MarkId { get; set; }
        public string Mark { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public string Color { get; set; }
        public decimal? Profit { get; set; } = 0; // Precio de venta  
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfit { get; set; } // Utilidad de ganancia para el trabajador
        public decimal WorkerProfitPercent { get; set; } // Utilidad de ganancia para el trabajador
        public string Metadata { get; set; }
        public decimal Expenses { get; set; } = 0; // Gastos asociados, que se le agregan al costo para formar el precio
    }
}
