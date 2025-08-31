using Application.MainModule.Common.Interfaces;
using Application.MainModule.Products.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Commands
{
    public class AdjustAllProductPriceCommand : IRequest<Unit>
    {
        public decimal ExchangeRate { get; set; }
    }

    public class AdjustAllProductPriceCommandHandler : IRequestHandler<AdjustAllProductPriceCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public AdjustAllProductPriceCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(AdjustAllProductPriceCommand request, CancellationToken cancellationToken)
        {
            decimal rate = request.ExchangeRate;

            foreach (var item in _context.Products)
            {
                /* compute price */
                item.Price = item.ExpectedProfit * rate + item.Cost + item.Expenses;
                

                /* compute real profit */
                item.Profit = item.Price - item.Cost - item.Expenses;

                /* compute worker profit */
                item.WorkerProfit = item.Profit * (decimal)((float)item.WorkerProfitPercent / 100.0f);
            }

            await _context.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
