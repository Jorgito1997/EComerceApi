using Application.MainModule.Common.Interfaces;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;

namespace Application.MainModule.Permissions.Queries.PermissionsList
{
    public class GetPermissionsListQuery : IRequest<IEnumerable<PermissionDto>>
    {
    }

    public class GetPermissionsListQueryHandler : IRequestHandler<GetPermissionsListQuery, IEnumerable<PermissionDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetPermissionsListQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PermissionDto>> Handle(GetPermissionsListQuery request, CancellationToken cancellationToken)
        {
            var r =  _context.Permissions.ProjectTo<PermissionDto>(_mapper.ConfigurationProvider);
            return r.ToList();
        }
    }
}