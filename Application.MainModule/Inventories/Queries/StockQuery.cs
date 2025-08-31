using Application.MainModule.Common.Interfaces;
using Application.MainModule.Inventories.Dtos;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Inventories.Queries
{

    public record StockQuery : IRequest<List<InventoryProductDto>>
    {
        public int BranchId { get; set; }
        public int UserId { get; set; }
        public bool MinStock { get; set; }

    }

    public class DownStockQueryHandler : IRequestHandler<StockQuery, List<InventoryProductDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public DownStockQueryHandler(IApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<List<InventoryProductDto>> Handle(StockQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            var rols = await _userManager.GetRolesAsync(user);

            string rolName = rols.FirstOrDefault();

            bool isAdmin = rolName.ToLower().Contains("admin");

            if (isAdmin) {
                var inv = _context.Inventories
                    .Include(x => x.Producto).ThenInclude(y => y.Category)
                    .Include(x => x.Warehouse).AsQueryable();

                inv = inv.Where(x => x.Warehouse.BranchId == request.BranchId);

                if (request.MinStock)
                    inv = inv.Where(x => x.Quantity <= x.Producto.MinStock);
                else
                    inv = inv.Where(x => x.Quantity >= x.Producto.MaxStock);

                return inv.Select(x => new InventoryProductDto()
                {
                    Id = x.ProductoId,
                    Count = x.Quantity,
                    Product = x.Producto.Category.Name,
                    Warehouse = x.Warehouse.Name
                }).ToList();
            }

            return null;
        }
    }
}
