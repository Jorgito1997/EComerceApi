using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using Application.MainModule.Products.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Products.Queries
{
    public record AllProductsCategoriesQuery : IRequest<List<ProductCategoryDto>>
    {
    }

    public class AllProductsCategoriesQueryHandler : IRequestHandler<AllProductsCategoriesQuery, List<ProductCategoryDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllProductsCategoriesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<List<ProductCategoryDto>> Handle(AllProductsCategoriesQuery request, CancellationToken cancellationToken)
        {
            return _context.ProductCategores.Where(y => y.Active == true).Select(x => new ProductCategoryDto { 
                Id = x.Id, 
                Name = x.Name, 
                Description = x.Description,
                ExpectedProfit = x.ExpectedProfit,
                WorkerProfitPercent = x.WorkerProfitPercent
            }).ToList();
        }
    }
}
