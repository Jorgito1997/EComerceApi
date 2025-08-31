using Application.MainModule.Common.Interfaces;
using Application.MainModule.Products.Commands;
using Application.MainModule.Products.Dtos;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Warehouses.Commands
{
    public class AddOrUpdateWarehouseCommand : IRequest<WarehouseDto>
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int BranchId { get; set; }
    }

    public class AddOrUpdateWarehouseCommandHandler : IRequestHandler<AddOrUpdateWarehouseCommand, WarehouseDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateWarehouseCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<WarehouseDto> Handle(AddOrUpdateWarehouseCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == request.Id);

            WarehouseDto dto = new WarehouseDto()
            {
                Name = request.Name,
                Description = request.Description,
            };

            if (item == null)
            {
                var entity = new Warehouse()
                {
                    Name = request.Name,
                    Description = request.Description,
                    Active = true,
                    BranchId = request.BranchId
                };

                _context.Warehouses.Add(entity);

                await _context.SaveChangesAsync();

                dto.Id = entity.Id;
            }
            else
            {
                dto.Id = item.Id;
                item.Description = request.Description;
                item.Name = request.Name;

                await _context.SaveChangesAsync();
            }

            return dto;
        }
    }
}
