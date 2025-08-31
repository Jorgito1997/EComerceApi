using Application.MainModule.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

using Domain.MainModule.Entities.Business;

namespace Application.MainModule.Currencies.Commands.AddOrUpdate
{
    public record class AddOrUpdateCurrencyCommand : IRequest
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; } 
        public string? Symbol { get; set; }
        public decimal? ExchangeRate { get; set; }
        public bool? Active { get; set; }
    }

    public class AddOrUpdateCurrencyCommandHandler : IRequestHandler<AddOrUpdateCurrencyCommand>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateCurrencyCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(AddOrUpdateCurrencyCommand request, CancellationToken cancellationToken)
        {
            var currency = await _context.Currencies.FirstOrDefaultAsync(x => x.Id == request.Id);
            if (currency == null)
            {
                currency = new Currency()
                {
                    Name = request.Name,
                    Code = request.Code,
                    Symbol = request.Symbol,
                    ExchangeRate = request.ExchangeRate != null ? (decimal)request.ExchangeRate : 0,
                    Active = true
                };
                _context.Currencies.Add(currency);
            }
            else
            {
                if (request.Name != null)
                    currency.Name = request.Name;

                if (request.Code != null)
                    currency.Code = request.Code;

                if (request.Symbol != null)
                    currency.Symbol = request.Symbol;

                if (request.ExchangeRate != null)
                    currency.ExchangeRate = request.ExchangeRate != null ? (decimal)request.ExchangeRate : 0;

                if (request.Active != null)
                    currency.Active = (bool)request.Active;

            }

            await _context.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
