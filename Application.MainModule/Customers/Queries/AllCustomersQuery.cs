using Application.MainModule.Customers.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Modules.Queries.ModulesGroupList;
using Application.MainModule.Roles.Queries.AllRols;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.MainModule.Common.Models;
using Application.MainModule.Common.Mappings;

namespace Application.MainModule.Customers.Queries.AllCheck
{
    public record AllCustomersQuery : IRequest<PaginatedStaticList<CustomerDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class AllCustomersQueryHandler : IRequestHandler<AllCustomersQuery, PaginatedStaticList<CustomerDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllCustomersQueryHandler(
            IApplicationDbContext context
            )
        {
            this._context = context;
        }

        public async Task<PaginatedStaticList<CustomerDto>> Handle(AllCustomersQuery request, CancellationToken cancellationToken)
        {
            var customers = _context.Customers.AsQueryable();

           
                  
            var result = await customers.PaginatedListAsync(request.PageNumber, request.PageSize);

            var res =  new PaginatedStaticList<CustomerDto>()
            {
                HasNextPage = result.HasNextPage,
                HasPreviousPage = result.HasPreviousPage,
                PageNumber = result.PageNumber,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = result.Items.Where(x => x.Active == true).Select(x => new CustomerDto()
                {
                    Address = x.Address,
                    DNI = x.DNI,
                    Email = x.Email,
                    Id = x.Id,
                    Name = x.Name,
                    PhoneNumber = x.PhoneNumber,
                    PhonePrefix = x.PhonePrefix
                }).ToList()
            };

            return res;
        }
    }
}

