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
    public class PaymentModeConfigurator : IEntityTypeConfiguration<PaymentMode>
    {
        public void Configure(EntityTypeBuilder<PaymentMode> builder)
        {
            builder.ToTable("payment_modes");
            builder.Property(x => x.Type).HasConversion<string>();
        }
    }
}
