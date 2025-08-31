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
    public class CustomerConfigurator : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("customer");
            builder.Property(e => e.PhonePrefix)
                  .IsRequired()
                  .HasMaxLength(3)
                  .IsFixedLength()
                  .HasColumnType("char(3)");

        }
    }

}
