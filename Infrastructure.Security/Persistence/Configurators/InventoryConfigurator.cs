using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.MainModule.Entities.Business;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class InventoryConfigurator : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.ToTable("inventories");

            builder.HasKey(i => new { i.WarehouseId, i.ProductoId, i.ProviderId });

            builder.Property(c => c.Location)
                   .HasMaxLength(250);


            builder.HasOne(ds => ds.Warehouse)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.WarehouseId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Producto)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.ProductoId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Provedor)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.ProviderId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.Property(x => x.CreationDate).HasDefaultValueSql("NOW(6)").ValueGeneratedOnAdd();
            builder.Property(x => x.ModificationDate).HasDefaultValueSql("NOW(6) ON UPDATE NOW(6)").ValueGeneratedOnAddOrUpdate();

            
        }
    }

}
