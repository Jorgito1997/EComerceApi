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
    public record AllWarehousesQuery : IRequest<List<WarehouseDto>>
    {
        public int BranchId { get; set; }
    }

    public class AllWarehousesQueryHandler : IRequestHandler<AllWarehousesQuery, List<WarehouseDto>>
    {
        private readonly IApplicationDbContext _context;

        public AllWarehousesQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<List<WarehouseDto>> Handle(AllWarehousesQuery request, CancellationToken cancellationToken)
        {
            return await _context.Warehouses.Where(x => x.Active == true && x.BranchId == request.BranchId).Select(y => new WarehouseDto()
            {
                Id = y.Id,
                Description = y.Description,
                Name = y.Name,
            }).ToListAsync();
        }
    }
}
