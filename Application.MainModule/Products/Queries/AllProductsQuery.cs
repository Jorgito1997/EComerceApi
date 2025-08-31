using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Models;
using Application.MainModule.Products.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Queries
{
    public record AllProductsQuery : IRequest<List<ProductDto>>
    {
        public string ?Filtro { get; set; }
        public int ?Category { get; set; }
        public int ?Trademark { get; set; }
    }

    public class AllProductsQuaaeryHandler : IRequestHandler<AllProductsQuery, List<ProductDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllProductsQuaaeryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductDto>> Handle(AllProductsQuery request, CancellationToken cancellationToken)
        {
            // Configuración inicial de la consulta
            var query = _context.Products
                .Include(x => x.CostCurrency)
                .Include(x => x.PriceCurrency)
                .Include(x => x.Category)
                .Where(x => x.Active == true);

            // Aplicar filtros según los parámetros de la solicitud
            if (request.Category.HasValue)
            {
                query = query.Where(x => x.CategoryId == request.Category);
            }

            if (!string.IsNullOrWhiteSpace(request.Filtro))
            {
                //var filter = request.Filtro.Trim();
                //query = query.Where(p => p.Model.Name.Contains(filter) ||
                //                        p.Model.Mark.Name.Contains(filter));
            }


            // Proyección a DTO (evita duplicación de código)
            var result = await query.Select(x => new ProductDto
            {
                Id = x.Id,
                Name = x.Description,
                Image = x.Image,
                Category = x.Category.Name,
                CategoryId = x.Category.Id,
                Cost = x.Cost,//x.Cost,
                CostCurrency = x.CostCurrency.Code,
                CostCurrencyId = x.CostCurrency.Id,
                Price = x.Price,
                PriceCurrency = x.PriceCurrency.Code,
                PriceCurrencyId = x.PriceCurrency.Id,
               
                MaxStock = x.MaxStock,
                MinStock = x.MinStock,
                Color = x.Color,
                Profit = x.Profit,
                WorkerProfit = x.WorkerProfit,
                ExpectedProfit = x.ExpectedProfit,
                Expenses = x.Expenses,
                Metadata = x.Metadata,
                WorkerProfitPercent = x.WorkerProfitPercent
            }).ToListAsync(cancellationToken);

            return result;
        }
    }
}
