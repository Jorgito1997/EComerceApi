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
    public class AddOrUpdateProductCategoryCommand : IRequest<ProductCategoryDto>
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal ExpectedProfit { get; set; } // Utilidad de esperada, la introduce el usuario
        public decimal WorkerProfitPercent { get; set; } // Porciento de ganancia para el trabajador de la utilidad real
    }

    public class AddOrUpdateProductCategoryCommandHandler : IRequestHandler<AddOrUpdateProductCategoryCommand, ProductCategoryDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateProductCategoryCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<ProductCategoryDto> Handle(AddOrUpdateProductCategoryCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.ProductCategores.FirstOrDefaultAsync(x => x.Id == request.Id);

            ProductCategoryDto dto = new ProductCategoryDto();
            dto.Name = request.Name;
            dto.Description = request.Description;
            dto.WorkerProfitPercent = request.WorkerProfitPercent;
            dto.ExpectedProfit = request.ExpectedProfit;

            if (item == null)
            {
                var prod = new ProductCategory()
                {
                    Name = request.Name,
                    Description = request.Description,
                    Active = true,
                    ExpectedProfit = request.ExpectedProfit,
                    WorkerProfitPercent = request.WorkerProfitPercent
                };

                
                _context.ProductCategores.Add(prod);
                await _context.SaveChangesAsync();

                dto.Id = prod.Id;
            }
            else
            {
                item.Name = request.Name;
                item.Description = request.Description;
                item.WorkerProfitPercent = request.WorkerProfitPercent;
                item.ExpectedProfit = request.ExpectedProfit;

                await _context.SaveChangesAsync();
            }

           

            return dto;
        }
    }
}
