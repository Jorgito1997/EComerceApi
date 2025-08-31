
using Application.MainModule.Common.Interfaces;
using Application.MainModule.PaymentMode.Dtos;
using Application.MainModule.Providers.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.MainModule.OrderSatuses.Queries.AllServices
{
    public record AllProvidersQuery : IRequest<List<ProviderDto>>
    {
    }

    public class AllProvidersQueryHandler : IRequestHandler<AllProvidersQuery, List<ProviderDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllProvidersQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<ProviderDto>> Handle(AllProvidersQuery request, CancellationToken cancellationToken)
        {
            var res = await _context.Providers.Select(x => new ProviderDto()
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Email = x.Email,
                Factory = x.Empresa,
                WebSite = x.Web,
                PhoneNumber = x.PhoneNumber,
                Info = x.Info
            }).ToListAsync();

            return res;
        }
    }
}
