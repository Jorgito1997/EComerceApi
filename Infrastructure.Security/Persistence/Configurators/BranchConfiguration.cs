using Domain.MainModule.Entities.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Action = Domain.MainModule.Entities.Business.Action;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("branches");
            builder.HasKey(c => c.Id); // Establecer Id como clave primaria
            builder.Property(x => x.CreationDate).HasDefaultValueSql("NOW(6)").ValueGeneratedOnAdd();
            builder.HasMany(b => b.SubBranches)
                    .WithOne(b => b.ParentBranch)
                    .HasForeignKey(b => b.ParentBranchId)
                    .OnDelete(DeleteBehavior.Restrict);  // Evita eliminación en cascada
            builder.Property(b => b.OpeningTime)
                    .HasColumnType("time"); // Tipo específico en BD
            builder.Property(b => b.ClosingTime)
                    .HasColumnType("time"); // Tipo específico en BD
        }
    }

}
