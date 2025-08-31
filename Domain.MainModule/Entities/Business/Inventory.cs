using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class Inventory
    {
        public int Quantity { get; set; }
        public Warehouse Warehouse { get; set; }
        public int WarehouseId { get; set; }
        public Product Producto { get; set; }
        public int ProductoId { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime ModificationDate { get; set; }
        public string Location { get; set; }
        public int ProviderId { get; set; }
        public Provider Provedor { get; set; }
    }
}
