using Application.MainModule.Accounts.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Accounts.Commands
{
    public class AddOrUpdateAccountCommand : IRequest<AccountDto>
    {
        public int? Id { get; set; }
        public decimal Credit { get; set; }
        public int CurrencyId { get; set; }
        public string? Metadata { get; set; }
        public int BranchId { get; set; }
    }

    public class AddOrUpdateAccountCommandHandler : IRequestHandler<AddOrUpdateAccountCommand, AccountDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateAccountCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<AccountDto> Handle(AddOrUpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == request.Id);

            AccountDto dto = new AccountDto()
            {
                CurrencyId = request.CurrencyId,
                Currency = _context.Currencies.Where(x => x.Id == request.CurrencyId).FirstOrDefault().Code,
                Credit = request.Credit,
                Metadata = request.Metadata
            };

            if (item == null)
            {
                var entity = new Account()
                {
                    CurrencyId = request.CurrencyId,
                    Credit = request.Credit,
                    Metadata = request.Metadata,
                    Active = true,
                    BranchId = request.BranchId,
                };

                _context.Accounts.Add(entity);

                await _context.SaveChangesAsync();

                dto.Id = entity.Id;
                dto.BranchId = request.BranchId;
            }
            else
            {
                item.Credit = dto.Credit;
                item.Metadata = dto.Metadata;
                item.CurrencyId = dto.CurrencyId;

                await _context.SaveChangesAsync();
            }

            return dto;
        }
    }
}
