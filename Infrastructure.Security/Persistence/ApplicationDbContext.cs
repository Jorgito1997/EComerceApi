using System.Reflection;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Configuration;
using Domain.MainModule.Entities.Business;
using Domain.MainModule.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Action = Domain.MainModule.Entities.Business.Action;

namespace Infrastructure.Security.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, int>, IApplicationDbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        #region DbSet
        public DbSet<Configuration> Configurations { get; set; }
        public DbSet<Domain.MainModule.Entities.Business.Module> Modules { get; set; }
        public DbSet<RolPermission> RolPermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Action> Actions { get; set; }
        public DbSet<IdentityUserRole<int>> LocalUserRoles
        {
            get => UserRoles;
            set => UserRoles = value;
        }
        public DbSet<ApplicationUser> LocalUser { get => Users; set => Users = value; }
        public DbSet<ApplicationRole> LocalRoles { get => Roles; set => Roles = value; }
        
        public DbSet<Customer> Customers { get; set; }
        
        public DbSet<Currency> Currencies { get; set; }

        
        public DbSet<Product> Products { get; set; }
        public DbSet<PaymentMode> PaymentModes { get; set; }
        
        public DbSet<Provider> Providers { get; set; }
        public DbSet<ProductCategory> ProductCategores { get; set; }
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryMovement> InventoryMovementTypes { get; set; }
        public DbSet<InventoryMovements> InventoryMovements { get; set; }
        public DbSet<Account> Accounts { get; set; }
        
        public DbSet<Branch> Branches { get; set; }


        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }

        public void SaveChanges()
        {
            base.SaveChanges();
        }

        #endregion


        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(builder);
        }

    }
}
