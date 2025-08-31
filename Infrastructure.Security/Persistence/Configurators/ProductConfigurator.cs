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
    public class ProductConfigurator : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");
            builder.HasKey(c => c.Id); // Establecer Id como clave primaria

            builder.Property(c => c.Description)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(c => c.MinStock)
                   .IsRequired();

            builder.Property(c => c.Cost)
                   .IsRequired();

            builder.Property(c => c.Price)
                   .IsRequired();

            builder.Property(c => c.Expenses)
                   .IsRequired();

            builder.Property(x => x.Profit).HasColumnType("decimal(65,2)");
            builder.Property(x => x.Price).HasColumnType("decimal(65,2)");
            builder.Property(x => x.Cost).HasColumnType("decimal(65,2)");
            builder.Property(x => x.Expenses).HasColumnType("decimal(65,2)");
            builder.Property(x => x.ExpectedProfit).HasColumnType("decimal(65,2)");
            builder.Property(x => x.WorkerProfit).HasColumnType("decimal(65,2)");
            builder.Property(x => x.WorkerProfitPercent).HasColumnType("decimal(65,2)");

            builder.HasOne(ds => ds.PriceCurrency)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.PriceCurrencyId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.CostCurrency)          // DeviceService tiene una Currency
                   .WithMany()                         // Currency puede estar en muchos DeviceService
                   .HasForeignKey(ds => ds.CostCurrencyId) // La clave foránea es CurrencyId
                   .IsRequired();                     // La relación es requerida (opcional, según tu necesidad)

            builder.HasOne(ds => ds.Category)          
                   .WithMany()                        
                   .HasForeignKey(ds => ds.CategoryId) 
                   .IsRequired();


        }
    }

    public class ProductCategoryConfigurator : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("product_categories");
            builder.HasKey(x => new { x.Id });
            builder.Property(x => x.CreationDate).HasDefaultValueSql("NOW(6)").ValueGeneratedOnAdd();

            builder.Property(x => x.ExpectedProfit).HasColumnType("decimal(65,2)");
            builder.Property(x => x.WorkerProfitPercent).HasColumnType("decimal(65,2)");
        }
    }
}
