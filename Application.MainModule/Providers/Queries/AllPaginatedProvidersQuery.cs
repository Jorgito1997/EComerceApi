using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Providers.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Products.Queries
{
    public record AllPaginatedProvidersQuery : IRequest<PaginatedStaticList<ProviderDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class AllProvidersQueryHandler : IRequestHandler<AllPaginatedProvidersQuery, PaginatedStaticList<ProviderDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllProvidersQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<PaginatedStaticList<ProviderDto>> Handle(AllPaginatedProvidersQuery request, CancellationToken cancellationToken)
        {
            var items = _context.Providers
                .AsQueryable();

            var result = await items.PaginatedListAsync(request.PageNumber, request.PageSize);

            return new PaginatedStaticList<ProviderDto>()
            {
                HasNextPage = result.HasNextPage,
                HasPreviousPage = result.HasPreviousPage,
                PageNumber = result.PageNumber,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = result.Items.Select(x => new ProviderDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    Description = x.Description,
                    Email = x.Email,
                    Factory = x.Empresa,
                    WebSite = x.Web,
                    PhoneNumber = x.PhoneNumber,
                    Info = x.Info
                }).ToList()
            };
        }
    }
}
