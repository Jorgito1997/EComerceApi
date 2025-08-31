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
    public class AccountConfigurator : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("accounts");
            builder.HasKey(c => c.Id); // Establecer Id como clave primaria


            builder.Property(c => c.Credit)
                    .HasColumnType("decimal(65,2)")
                    .IsRequired();


            builder.HasOne(ds => ds.Currency)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.CurrencyId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Branch)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.BranchId); // La clave foránea es CurrencyId

            builder.Property(x => x.CreationDate).HasDefaultValueSql("NOW(6)").ValueGeneratedOnAdd();

        }
    }


}
