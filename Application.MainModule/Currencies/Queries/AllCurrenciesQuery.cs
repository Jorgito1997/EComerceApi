using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Models;
using Application.MainModule.Currencies.Dto;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Currencies.Queries
{
    public record AllCurrenciesQuery : IRequest<List<CurrencyDto>>
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
    }


    public class AllCurrenciesQueryHandler : IRequestHandler<AllCurrenciesQuery, List<CurrencyDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllCurrenciesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<CurrencyDto>> Handle(AllCurrenciesQuery request, CancellationToken cancellationToken)
        {
            if (request.Id == null && request.Name == null)
            {
                var res = _context.Currencies.Select(x => new CurrencyDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    Code = x.Code,
                    ExchangeRate = x.ExchangeRate,
                    Symbol = x.Symbol,
                    Active = x.Active
                }).ToList();
                
                return res;
            } else
            {
                if (request.Id != null)
                {
                    var res = _context.Currencies.Select(x => new CurrencyDto()
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Code = x.Code,
                        ExchangeRate = x.ExchangeRate,
                        Symbol = x.Symbol,
                        Active = x.Active
                    }).Where(y => y.Id == request.Id && y.Active == true).ToList();

                    return res;
                } else
                {
                    if (request.Name != null)
                    {
                        var res = _context.Currencies.Select(x => new CurrencyDto()
                        {
                            Id = x.Id,
                            Name = x.Name,
                            Code = x.Code,
                            ExchangeRate = x.ExchangeRate,
                            Symbol = x.Symbol,
                            Active = x.Active
                        }).Where(y => y.Name.Contains(request.Name) && y.Active == true).ToList();

                        return res;
                    }
                }

            }

            return null;

        }
    }
}
