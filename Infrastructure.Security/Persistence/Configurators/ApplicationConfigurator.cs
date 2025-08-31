using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class ApplicationConfigurator : IEntityTypeConfiguration<Domain.MainModule.Configuration.Configuration>
    {
        public void Configure(EntityTypeBuilder<Domain.MainModule.Configuration.Configuration> builder)
        {
            builder.ToTable("configuration");
            builder.Property(p => p.Description)
                .IsRequired(false)
                .HasMaxLength(200);

            builder.Property(p => p.TypeOf)
                .IsRequired(false);
        }
    }
}
