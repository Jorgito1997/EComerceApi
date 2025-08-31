using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class Product
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; } = 0; // Precio de venta  
        public Currency CostCurrency { get; set; }
        public int CostCurrencyId { get; set; }
        public Currency PriceCurrency { get; set; }
        public int PriceCurrencyId { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public string Image { get; set; }
        public ProductCategory Category { get; set; }
        public int CategoryId { get; set; }
        public bool Active { get; set; }
        public string Color { get; set; }
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfit { get; set; } // Utilidad de ganancia para el trabajador
        public decimal WorkerProfitPercent { get; set; } // Utilidad de ganancia para el trabajador
        public decimal Profit { get; set; } // Utilidad real del producto
        public string Metadata { get; set; }
        public decimal Cost { get; set; } // Valor de compra
        public decimal Expenses { get; set; } = 0; // Gastos asociados, que se le agregan al costo para formar el precio
    }
}
