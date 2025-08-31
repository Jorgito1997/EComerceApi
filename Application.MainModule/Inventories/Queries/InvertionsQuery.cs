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

    public record InvertionsQuery : IRequest<List<InvertionDto>>
    {
        public int BranchId { get; set; }
        public int UserId { get; set; }
    }

    public class InvertionsQueryHandler : IRequestHandler<InvertionsQuery, List<InvertionDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public InvertionsQueryHandler(IApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task<List<InvertionDto>> Handle(InvertionsQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            var rols = await _userManager.GetRolesAsync(user);

            string rolName = rols.FirstOrDefault();

            bool isAdmin = rolName.ToLower().Contains("admin");

            if (isAdmin) {
                var inv = _context.Inventories
                    .Include(x => x.Producto).ThenInclude(y => y.PriceCurrency)
                    .Include(x => x.Warehouse).AsQueryable();

                inv = inv.Where(x => x.Warehouse.BranchId == request.BranchId);

                var resultado = inv
                    .GroupBy(x => x.Warehouse.Name) // Agrupar solo por nombre de almacén
                    .Select(g => new InvertionDto()
                    {
                        Warehouse = g.Key, // Nombre del almacén
                        Value = g.Sum(x => x.Quantity * x.Producto.Cost * x.Producto.PriceCurrency.ExchangeRate) // Suma de cantidades
                                                       // Para el valor monetario descomenta esta línea:
                                                       // Value = g.Sum(x => x.Quantity * (x.Producto.Price * x.Producto.PriceCurrency.ExchangeRate))
                    })
                    .ToList();

                return resultado;
            }

            return null;
        }
    }
}
