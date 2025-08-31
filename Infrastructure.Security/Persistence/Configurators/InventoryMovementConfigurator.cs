using Domain.MainModule.Entities.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class InventoryMovementConfigurator : IEntityTypeConfiguration<InventoryMovement>
    {
        public void Configure(EntityTypeBuilder<InventoryMovement> builder)
        {
            builder.ToTable("inventory_movements_types");
            builder.Property(x => x.Type).HasConversion<string>();
        }
    }
}
