using Application.MainModule.Accounts.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Sales.Queries;
using Application.MainModule.Warehouses.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Accounts.Queries
{
    public class AllAccountsQuery : IRequest<List<AccountDto>>
    {
        public int BranchId { get; set; }
    }

    public class AllAccountsQueryHandler : IRequestHandler<AllAccountsQuery, List<AccountDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllAccountsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<AccountDto>> Handle(AllAccountsQuery request, CancellationToken cancellationToken)
        {
            
            return await _context.Accounts
                .Include(c => c.Currency)
                .Where(x => x.Active == true && x.BranchId == request.BranchId)
                .Select(y => new AccountDto()
            {
                Id = y.Id,
                Credit = y.Credit,
                Currency = y.Currency.Code,
                CurrencyId = y.Currency.Id,
                Metadata = y.Metadata
            }).ToListAsync();
        }
    }
}
