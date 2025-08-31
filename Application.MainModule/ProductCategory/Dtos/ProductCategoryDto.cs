using Domain.MainModule.Entities.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Dtos
{
    public class ProductCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfitPercent { get; set; } // Porciento de ganancia para el trabajador de la utilidad real
    }
}
