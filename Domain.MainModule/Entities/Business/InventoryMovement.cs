using Domain.MainModule.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.MainModule.Entities.Business
{
    public class InventoryMovement
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public InventoryMovementType Type { get; set; }
    }
}
