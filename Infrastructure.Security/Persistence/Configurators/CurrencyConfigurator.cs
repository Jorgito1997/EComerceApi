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
    public class CurrencyConfigurator : IEntityTypeConfiguration<Currency>
    {
        public void Configure(EntityTypeBuilder<Currency> builder)
        {
            builder.ToTable("currencies");
            builder.HasKey(c => c.Id); // Establecer Id como clave primaria

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.Code)
                   .IsRequired()
                   .HasMaxLength(3);

            builder.Property(x => x.ExchangeRate).HasColumnType("decimal(8,2)");


        }
    }
}
