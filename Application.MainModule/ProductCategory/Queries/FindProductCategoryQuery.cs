using Application.MainModule.Common.Interfaces;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Products.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Products.Queries
{
    public record FindProductCategoryQuery : IRequest<ProductCategoryDto>
    {
        public int CategoryId { get; set; }
    }

    public class FindProductCategoryQueryHandler : IRequestHandler<FindProductCategoryQuery, ProductCategoryDto>
    {
        private readonly IApplicationDbContext _context;

        public FindProductCategoryQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<ProductCategoryDto> Handle(FindProductCategoryQuery request, CancellationToken cancellationToken)
        {
            return _context.ProductCategores.Where(y => y.Active == true && y.Id == request.CategoryId).Select(x => new ProductCategoryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                ExpectedProfit = x.ExpectedProfit,
                WorkerProfitPercent = x.WorkerProfitPercent
            }).FirstOrDefault();
        }
    }
}
