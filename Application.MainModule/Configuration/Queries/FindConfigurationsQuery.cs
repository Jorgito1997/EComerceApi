using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Configuration;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Configuration.Queries
{
    public record FindConfigurationsQuery : IRequest<List<ConfigurationDTO>>
    {
        public ConfigurationType? ConfigurationType { get; init; }
    }

    public class FindConfigurationsQueryHandler : IRequestHandler<FindConfigurationsQuery, List<ConfigurationDTO>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public FindConfigurationsQueryHandler(
            IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<List<ConfigurationDTO>> Handle(FindConfigurationsQuery request, CancellationToken cancellationToken)
        {
            var res = _context.Configurations.Where(x => x.Type == request.ConfigurationType).Select(y => new ConfigurationDTO()
            {
                Id = y.Id,
                Key = y.Key,
                Value = y.Value,
                Description = y.Description,
            }).ToList();

            return res;
        }
    }
}
