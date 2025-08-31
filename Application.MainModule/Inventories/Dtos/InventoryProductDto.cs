using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Inventories.Dtos
{
    public class InventoryProductDto
    {
        public int Id { get; set; }
        public int WarehouseId { get; set; }
        public string Warehouse { get; set; }
        public int ProductId { get; set; }
        public string Product { get; set; }
        public int Count { get; set; }
    }
}
