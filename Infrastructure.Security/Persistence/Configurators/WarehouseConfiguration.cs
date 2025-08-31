using Domain.MainModule.Entities.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Action = Domain.MainModule.Entities.Business.Action;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.ToTable("warehouses");
            builder.HasOne(ds => ds.Branch)          // DeviceService tiene una Currency
                .WithMany()                         // Currency puede estar en muchos DeviceService
                .HasForeignKey(ds => ds.BranchId); // La clave foránea es CurrencyId
        }
    }

}
