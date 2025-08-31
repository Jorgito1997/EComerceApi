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
    public class InventoryMovementsConfigurator : IEntityTypeConfiguration<InventoryMovements>
    {
        public void Configure(EntityTypeBuilder<InventoryMovements> builder)
        {
            builder.ToTable("inventory_movements");
            builder.HasKey(i => i.Id);


            builder.HasOne(ds => ds.SrcWarehouse)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.SrcWarehouseId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.DstWarehouse)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.DstWarehouseId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Product)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.ProductId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Type)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.TypeId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.User)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.UserId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            //builder.HasOne(ds => ds.Proveedor)          // DeviceService tiene una Currency
            //       .WithMany()                         // Currency puede estar en muchos DeviceService
            //       .HasForeignKey(ds => ds.ProviderId) // La clave foránea es CurrencyId
            //       .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.Property(x => x.CreationDate).HasDefaultValueSql("NOW(6)").ValueGeneratedOnAdd();
        }
    }

}
