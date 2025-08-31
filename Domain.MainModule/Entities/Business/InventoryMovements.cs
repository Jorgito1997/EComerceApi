using Domain.MainModule.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class InventoryMovements
    {
        public int Id { get; set; }
        public Product Product { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public Warehouse SrcWarehouse { get; set; }
        public int SrcWarehouseId { get; set; }
        public Warehouse DstWarehouse { get; set; }
        public int DstWarehouseId { get; set; }
        public string ReferenceNumber { get; set; }
        public InventoryMovement Type { get; set; }
        public int TypeId { get; set; }
        public ApplicationUser User { get; set; }
        public int UserId { get; set; }
        public DateTime CreationDate { get; set; }
        public string Metadata { get; set; }


    }
}
