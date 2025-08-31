using Application.MainModule.Common.Interfaces;
using Application.MainModule.Products.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Commands
{
    public class AddOrUpdateProductCommand : IRequest<ProductDto>
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public decimal Cost { get; set; } // Valor de compra
        public decimal Price { get; set; } = 0; // Precio de venta  
        public int CostCurrencyId { get; set; }
        public int PriceCurrencyId { get; set; }
        public string? Image { get; set; }
        //public int ProviderId { get; set; }
        public int ModelId { get; set; }
        public int MinStock { get; set; }
        public int MaxStock { get; set; }
        public string Color { get; set; }
        public decimal? Profit { get; set; } // Valor de compra
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfit { get; set; } // Utilidad de ganancia para el trabajador
        public decimal WorkerProfitPercent { get; set; } // Utilidad de ganancia para el trabajador
        public string Metadata { get; set; }
        public decimal Expenses { get; set; } = 0; // Gastos asociados, que se le agregan al costo para formar el precio
    }

    public class AddOrUpdateProductCommandHandler : IRequestHandler<AddOrUpdateProductCommand, ProductDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateProductCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<ProductDto> Handle(AddOrUpdateProductCommand request, CancellationToken cancellationToken)
        {
            var item = request.Id.HasValue ? await _context.Products.FirstOrDefaultAsync(x => x.Id == request.Id) : null;

            ProductDto dto = new ProductDto()
            {
                Name = request.Name,
                CategoryId = request.CategoryId,
                Cost = request.Cost,
                Price = request.Price,
                CostCurrencyId = request.CostCurrencyId,
                PriceCurrencyId = request.PriceCurrencyId,
                Image = request.Image,
                //ProviderId = request.ProviderId,
                ModelId = request.ModelId,
               
                Category = _context.ProductCategores.Where(x => x.Id == request.CategoryId).Select(y => y.Name).FirstOrDefault(),
                CostCurrency = _context.Currencies.Where(x => x.Id == request.CostCurrencyId).Select(y => y.Code).FirstOrDefault(),
                PriceCurrency = _context.Currencies.Where(x => x.Id == request.PriceCurrencyId).Select(y => y.Code).FirstOrDefault(),
                //ProviderName = _context.Providers.Where(x => x.Id == request.ProviderId).Select(y => y.Name).FirstOrDefault(),
                MinStock = request.MinStock,
                MaxStock = request.MaxStock,
                Color = request.Color,
                Metadata = request.Metadata,
                Expenses = request.Expenses,
                ExpectedProfit = request.ExpectedProfit,
                WorkerProfit = request.WorkerProfit,
                WorkerProfitPercent = request.WorkerProfitPercent,
                Profit = request.Profit,
            };

            if (item == null)
            {
                var prod = new Product()
                {
                    Description = request.Name,
                    Cost = request.Cost,
                    CategoryId = request.CategoryId,
                    Profit = request.Profit.HasValue ? request.Profit.Value : 0,
                    Price = request.Price,
                    CostCurrencyId = request.CostCurrencyId,
                    PriceCurrencyId = request.PriceCurrencyId,
                    MinStock = request.MinStock,
                    MaxStock = request.MaxStock,
                    Image = request.Image,
                    //ProveedorId = request.ProviderId,
                    Active = true,
                    Color = request.Color,
                    Metadata = request.Metadata,
                    WorkerProfit = request.WorkerProfit,
                    WorkerProfitPercent = request.WorkerProfitPercent,
                    ExpectedProfit = request.ExpectedProfit,
                    Expenses = request.Expenses,
                };

                _context.Products.Add(prod);

                await _context.SaveChangesAsync();

                dto.Id = prod.Id;
            }
            else
            {
                dto.Id = request.Id.Value;
                item.Description = request.Name;
                item.CategoryId = request.CategoryId;
                item.Price = request.Price;
                item.CostCurrencyId = request.CostCurrencyId;
                item.PriceCurrencyId = request.PriceCurrencyId;
                item.Image = request.Image;
                item.MinStock = request.MinStock;
                item.MaxStock = request.MaxStock;
                //item.ProveedorId = request.ProviderId;
                item.Color = request.Color;
                item.Price = request.Price;
                item.Cost = request.Cost;
                item.Expenses = request.Expenses;
                item.Metadata = request.Metadata;
                item.WorkerProfit = request.WorkerProfit;
                item.WorkerProfitPercent = request.WorkerProfitPercent;
                item.ExpectedProfit = request.ExpectedProfit;
                item.Profit = request.Profit.HasValue ? request.Profit.Value : 0;

                await _context.SaveChangesAsync();
            }



            return dto;
        }
    }
}
