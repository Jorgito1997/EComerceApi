using Domain.MainModule.Entities.Business;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Action = Domain.MainModule.Entities.Business.Action;

namespace Infrastructure.Security.Persistence.Configurators
{
    public class ModuleConfiguration : IEntityTypeConfiguration<Module>
    {
        public void Configure(EntityTypeBuilder<Module> builder)
        {
            builder.ToTable("modules");
        }
    }


    public class ActionConfiguration : IEntityTypeConfiguration<Action>
    {
        public void Configure(EntityTypeBuilder<Action> builder)
        {
            builder.ToTable("actions");
        }
    }

    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("permissions");
            builder.HasOne(x => x.Module).WithMany(x => x.Permissions).HasForeignKey(x => x.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Action).WithMany(x => x.Permissions).HasForeignKey(x => x.ActionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }


    public class RolPermissionConfiguration : IEntityTypeConfiguration<RolPermission>
    {
        public void Configure(EntityTypeBuilder<RolPermission> builder)
        {
            builder.ToTable("rol_permissions");
            builder.HasOne(x => x.Role).WithMany(x => x.RolPermissions).HasForeignKey(x => x.RolId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Permission).WithMany(x => x.RolPermissions).HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
    {
        public void Configure(EntityTypeBuilder<UserPermission> builder)
        {
            builder.ToTable("user_permissions");
            builder.HasOne(x => x.User).WithMany(x => x.UserPermissions).HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Permission).WithMany(x => x.UserPermissions).HasForeignKey(x => x.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
