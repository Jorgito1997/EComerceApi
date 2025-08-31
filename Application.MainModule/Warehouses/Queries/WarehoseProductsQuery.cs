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
    public record WarehoseProductsQuery : IRequest<List<WarehouseProductDto>>
    {
        public int WarehouseId { get; set; }
        public int? Category { get; set; }
        public int? Trademark { get; set; }
    }

    public class WarehoseIProductsQueryHandler : IRequestHandler<WarehoseProductsQuery, List<WarehouseProductDto>>
    {
        private readonly IApplicationDbContext _context;

        public WarehoseIProductsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<WarehouseProductDto>> Handle(WarehoseProductsQuery request, CancellationToken cancellationToken)
        {
            var inv = _context.Inventories
                            
                            .Include(x => x.Producto).ThenInclude(y => y.Category)
                            .Include(x => x.Producto).ThenInclude(y => y.CostCurrency)
                            .Include(x => x.Producto).ThenInclude(y => y.PriceCurrency)
                            .Include(x => x.Provedor)
                            .Where(x => x.WarehouseId == request.WarehouseId)
                            .AsQueryable();

            if (request.Category.HasValue && request.Category.Value > 0)
                inv = inv.Where(x => x.Producto.CategoryId == request.Category.Value);


            var res = await inv.Select(x => new WarehouseProductDto()
            {
                Id = x.Producto.Id,
                Quantity = x.Quantity,
                
                Category = x.Producto.Category.Name,
                CategoryId = x.Producto.Category.Id,
                Price = x.Producto.Price,
                PriceCurrency = x.Producto.PriceCurrency.Code,
                Cost = x.Producto.Price + x.Producto.Price * x.Producto.Profit,
                CostCurrency = x.Producto.CostCurrency.Code,
                CostCurrencyId = x.Producto.CostCurrency.Id,
                Image = x.Producto.Image,
                MinStock = x.Producto.MinStock,
                MaxStock = x.Producto.MaxStock,
                ProviderId = x.ProviderId
            }).ToListAsync();

            return res;
        }
    }
}
