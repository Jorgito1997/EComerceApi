using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.MainModule.Entities.Business;
using System.Reflection.Emit;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class ProviderConfigurator : IEntityTypeConfiguration<Provider>
    {
        public void Configure(EntityTypeBuilder<Provider> builder)
        {
            builder.ToTable("providers");
            builder.HasKey(x => new { x.Id });
        }
    }
}
