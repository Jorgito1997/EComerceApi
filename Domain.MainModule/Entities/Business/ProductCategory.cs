using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class ProductCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime CreationDate { get; set; }
        public bool Active { get; set; } = true;
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfitPercent { get; set; } // Porciento de ganancia para el trabajador de la utilidad real
    }
}
