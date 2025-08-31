using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Configuration;
using MediatR;

namespace Application.MainModule.Configuration.Queries
{
    public record ListConfigurationsQuery: IRequest<PaginatedList<ConfigurationDTO>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
        public ConfigurationType? ConfigurationType { get; init; }
        public string? Key { get; init; }
    }

    public class ListConfigurationsQueryHandler : IRequestHandler<ListConfigurationsQuery, PaginatedList<ConfigurationDTO>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ListConfigurationsQueryHandler(
            IApplicationDbContext context,
            IMapper mapper)
        {
            this._context = context;
            this._mapper = mapper;
        }

        public async Task<PaginatedList<ConfigurationDTO>> Handle(ListConfigurationsQuery request, CancellationToken cancellationToken)
        {
            var queryable = _context.Configurations.AsQueryable();

            if (request.ConfigurationType != null)
                queryable = queryable.Where(x => x.Type == request.ConfigurationType);

            if (request.Key != null)
                queryable = queryable.Where(x => x.Key == request.Key);

            return await queryable.ProjectTo<ConfigurationDTO>(_mapper.ConfigurationProvider).PaginatedListAsync(request.PageNumber, request.PageSize);
           
        }
    }
}
