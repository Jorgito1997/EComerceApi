
using Application.MainModule.Common.Interfaces;
using Application.MainModule.PaymentMode.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace Application.MainModule.OrderSatuses.Queries.AllServices
{
    public record AllPaymentModesQuery : IRequest<List<PaymentModeDto>>
    {
    }

    public class AllPaymentModesQueryHandler : IRequestHandler<AllPaymentModesQuery, List<PaymentModeDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllPaymentModesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<PaymentModeDto>> Handle(AllPaymentModesQuery request, CancellationToken cancellationToken)
        {
            var res = await _context.PaymentModes.Select(x => new PaymentModeDto()
            {
                Id = x.Id,
                Name = x.Name,
                TypeName = x.Type.ToString()
            }).ToListAsync();

            return res;
        }
    }
}
