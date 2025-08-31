using Application.MainModule.Configuration.Commands.AddConfiguration;
using Application.MainModule.Configuration.Commands.UpdateConfiguration;
using Application.MainModule.Configuration.Queries;
using Application.MainModule.Modules.Commands.AddOrUpdate;
using AutoMapper;
using Application.MainModule.Modules.Queries.ModulesList;
using Application.MainModule.Permissions.Queries.PermissionsList;
using Domain.MainModule.Entities.Business;
using Domain.MainModule.Entities.Identity;
using Application.MainModule.Roles.Queries.AllRols;
using Application.MainModule.Users.Queries.ListUsers;

namespace Application.MainModule.Common.Mappings
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<AddConfigurationCommand, Domain.MainModule.Configuration.Configuration>();
            CreateMap<Domain.MainModule.Configuration.Configuration, ConfigurationDTO>();
            CreateMap<UpdateConfigurationCommand, Domain.MainModule.Configuration.Configuration>();
            CreateMap<ModuleDto, Module>().ReverseMap();
            CreateMap<AddOrUpdateModuleCommand, Module>().ReverseMap();
            CreateMap<PermissionDto, Permission>().ReverseMap();
            CreateMap<ApplicationRole, RoleDto>().ReverseMap();
            CreateMap<ApplicationUser, ApplicationUserDto>().ReverseMap();
            CreateMap<ApplicationRole, RoleDto>();
        }
    }
}
