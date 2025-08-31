using Application.MainModule.Common.Interfaces;
using Application.MainModule.PaymentMode.Dtos;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Sales.Queries
{
    public record WarehoseInventoryQuery : IRequest<List<InventoryProductDto>>
    {
        public int Id { get; set; }
    }

    public class WarehoseInventoryQueryHandler : IRequestHandler<WarehoseInventoryQuery, List<InventoryProductDto>>
    {
        private readonly IApplicationDbContext _context;

        public WarehoseInventoryQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<InventoryProductDto>> Handle(WarehoseInventoryQuery request, CancellationToken cancellationToken)
        {
            var inv = _context.Inventories
                
                .Include(x => x.Producto).ThenInclude(y => y.Category)
                .Where(x => x.WarehouseId == request.Id)
                .AsQueryable();

            var res = await inv.Select(x => new InventoryProductDto()
            {
                Count = x.Quantity,
                Category = x.Producto.Category.Name,
                ProductId = x.Producto.Id,
                WarehouseId = x.WarehouseId,
                Provider = x.Provedor.Name,
                ProviderId = x.ProviderId,
                Cost = x.Producto.Cost,
                Price = x.Producto.Price,
                PriceCurrency = x.Producto.PriceCurrency.Code,
                PriceCurrencyId = x.Producto.PriceCurrencyId,
                Profit = x.Producto.Profit,
                WorkerProfit = x.Producto.WorkerProfit,

            }).ToListAsync();

            return res;
        }
    }
}
