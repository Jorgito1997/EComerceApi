using Application.MainModule.Common.Interfaces;
using Application.MainModule.Customers.Dtos;

using MediatR;


namespace Application.MainModule.Customers.Queries
{
    public record class SearchCustomerQuery : IRequest<List<CustomerDto>>
    {
        public string value { get; set; }
    }

    public class SearchCustomerQueryHandler : IRequestHandler<SearchCustomerQuery, List<CustomerDto>>
    {
        private readonly IApplicationDbContext _context;

        public SearchCustomerQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> Handle(SearchCustomerQuery request, CancellationToken cancellationToken)
        {
            var customers = _context.Customers;

            var res = customers.Where(x => x.Active == true).Select(x => new CustomerDto()
            {
                Address = x.Address,
                DNI = x.DNI,
                Email = x.Email,
                Id = x.Id,
                Name = x.Name,
                PhoneNumber = x.PhoneNumber,
                PhonePrefix = x.PhonePrefix,
            }).Where(
                x => x.Name.Contains(request.value) ||
                x.DNI.Contains(request.value) ||
                x.Email.Contains(request.value) ||
                x.PhoneNumber.Contains(request.value)
            ).ToList();

            return res;
        }



    }
}
