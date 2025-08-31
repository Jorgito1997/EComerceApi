using Domain.MainModule.Entities.Business;
using Domain.MainModule.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Common.Interfaces
{
    public interface IApplicationDbContext 
    {
        public DbSet<Domain.MainModule.Configuration.Configuration> Configurations { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<RolPermission> RolPermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<Domain.MainModule.Entities.Business.Action> Actions { get; set; }
        public DbSet<IdentityUserRole<int>> LocalUserRoles { get; set; }
        public DbSet<ApplicationUser> LocalUser { get; set; }
        public DbSet<ApplicationRole> LocalRoles { get; set; }
        
        public DbSet<Customer> Customers { get; set; }
        
        public DbSet<Currency> Currencies { get; set; }
        
        public DbSet<Product> Products { get; set; }
        public DbSet<Domain.MainModule.Entities.Business.PaymentMode> PaymentModes { get; set; }
        
        public DbSet<Provider> Providers { get; set; }
        public DbSet<ProductCategory> ProductCategores { get; set; }
      
        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryMovement> InventoryMovementTypes { get; set; }
        public DbSet<InventoryMovements> InventoryMovements { get; set; }
        public DbSet<Account> Accounts { get; set; }
        
        public DbSet<Branch> Branches { get; set; }
        public Task<int> SaveChangesAsync();
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken);

        public void SaveChanges();
    }

}
