using AutoMapper;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Roles.Queries.AllRols
{
    public record AllRoleQuery: IRequest<List<RoleDto>>
    {
    }

    public class AllRoleQueryHandler : IRequestHandler<AllRoleQuery, List<RoleDto>>
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly IMapper _mapper;

        public AllRoleQueryHandler(
            RoleManager<ApplicationRole> roleManager,
            IMapper mapper)
        {
            this._roleManager = roleManager;
            this._mapper = mapper;
        }

        public async Task<List<RoleDto>> Handle(AllRoleQuery request, CancellationToken cancellationToken)
        {
           var roles = await _roleManager.Roles.ToListAsync(cancellationToken);

            return _mapper.Map<List<RoleDto>>(roles);
        }
    }
}
