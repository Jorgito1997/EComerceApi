using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.MainModule.Entities.Identity;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class ApplicationUserConfigurator : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(p => p.FirtsName)
                  .HasMaxLength(100);
            builder.Property(p => p.LastName)
                  .HasMaxLength(200);

            builder.HasOne(ds => ds.Branch)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.BranchId); // La clave foránea es CurrencyId

        }
    }
}
