using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using Application.MainModule.Products.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Products.Queries
{
    public record AllPaginatedProductsQuery : IRequest<PaginatedStaticList<ProductDto>>
    {
        public int? StatusId { get; set; }
        public string? Query { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public class AllPaginatedProductsQueryHandler : IRequestHandler<AllPaginatedProductsQuery, PaginatedStaticList<ProductDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllPaginatedProductsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<PaginatedStaticList<ProductDto>> Handle(AllPaginatedProductsQuery request, CancellationToken cancellationToken)
        {
            var items = _context.Products
                .Include(x => x.CostCurrency)
                .Include(x => x.PriceCurrency)
                .Include(x => x.Category)
                //.Include(x => x.Proveedor)
                .AsQueryable();

            var result = await items.PaginatedListAsync(request.PageNumber, request.PageSize);

            return new PaginatedStaticList<ProductDto>()
            {
                HasNextPage = result.HasNextPage,
                HasPreviousPage = result.HasPreviousPage,
                PageNumber = result.PageNumber,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages,
                Items = result.Items.Where(y => y.Active == true).Select(x => new ProductDto()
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
                    //ProviderId = x.ProveedorId,
                    //ProviderName = x.Proveedor.Name,
                    
                    MaxStock = x.MaxStock,
                    MinStock = x.MinStock,
                    Color = x.Color,
                    Profit = x.Profit,
                    ExpectedProfit = x.ExpectedProfit,
                    WorkerProfit = x.WorkerProfit,
                    Metadata = x.Metadata,
                    Expenses = x.Expenses,
                    WorkerProfitPercent = x.WorkerProfitPercent

                }).ToList()
            };
        }
    }
}
