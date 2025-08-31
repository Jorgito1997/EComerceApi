using Application.MainModule.Common.Interfaces;
using Application.MainModule.Customers.Dtos;
using MediatR;


namespace Application.MainModule.Customers.Queries
{
    public record class FindCustomerQuery : IRequest<List<CustomerDto>>
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? NameQuery { get; set; }
    }

    public class FindCustomerQueryHandler : IRequestHandler<FindCustomerQuery, List<CustomerDto>>
    {
        private readonly IApplicationDbContext _context;

        public FindCustomerQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerDto>> Handle(FindCustomerQuery request, CancellationToken cancellationToken)
        {
            //if (request.Id > 0)
            //    return await HandleById(request, cancellationToken);
            //else
            //    if (request.Name != null && request.Name != "")
            //    return await HandleByName(request, cancellationToken);
            //else
            //     if (request.Email != null && request.Email != "")
            //    return await HandleByEmail(request, cancellationToken);
            //else

            if (request.Email != null && request.Email != "")
                return await HandleByEmail(request, cancellationToken);
            else
            if (request.NameQuery != null && request.NameQuery != "")
                return await HandleByNameQuery(request, cancellationToken);
            else
            if (request.Name != null && request.Name != "")
                return await HandleByName(request, cancellationToken);
            else
                return await HandleAll(request, cancellationToken);
        }

        //public async Task<List<CustomerDto>> Handle(FindCustomerQuery request, CancellationToken cancellationToken)
        //{
        //    return await HandleByName(request, cancellationToken);
        //}

        public async Task<List<CustomerDto>> HandleAll(FindCustomerQuery request, CancellationToken cancellationToken)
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
                PhonePrefix = x.PhonePrefix
            }).ToList();

            return res;
        }

        public async Task<List<CustomerDto>> HandleById(FindCustomerQuery request, CancellationToken cancellationToken)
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
                PhonePrefix = x.PhonePrefix
            }).Where(x => x.Id == request.Id).ToList();

            return res;
        }

        public async Task<List<CustomerDto>> HandleByName(FindCustomerQuery request, CancellationToken cancellationToken)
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
                PhonePrefix = x.PhonePrefix
            }).Where(x => x.Name.Contains(request.Name) ||
            x.DNI.Contains(request.Name) ||
            x.PhoneNumber.Contains(request.Name)

            ).ToList();

            return res;
        }

        public async Task<List<CustomerDto>> HandleByNameQuery(FindCustomerQuery request, CancellationToken cancellationToken)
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
                PhonePrefix = x.PhonePrefix
            }).Where(x => x.Name.Contains(request.NameQuery)

            ).ToList();

            return res;
        }

        public async Task<List<CustomerDto>> HandleByEmail(FindCustomerQuery request, CancellationToken cancellationToken)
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
                PhonePrefix = x.PhonePrefix
            }).Where(x => x.Email == request.Email).ToList();

            return res;
        }
    }
}
