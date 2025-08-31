using Application.MainModule.Common.Interfaces;
using Application.MainModule.Inventories.Dtos;
using Application.MainModule.Warehouses.Commands;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Inventories.Commands
{
    public class InventoryProduct
    {
        public int WarehouseId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public int AccountId { get; set; }
        public decimal Cost { get; set; }
        public decimal Tax { get; set; }
        public int ProviderId { get; set; }
    }

    public class AddInventoryProductCommand : IRequest
    {   
        public string Comment { get; set; }

        public int UserId { get; set; }

        public List<InventoryProduct> Products { get; set; }
    }

    public class AddOrUpdateInventoryProductHandler : IRequestHandler<AddInventoryProductCommand>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateInventoryProductHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(AddInventoryProductCommand request, CancellationToken cancellationToken)
        {
            foreach(var item in request.Products)
            {

            }

            return Unit.Value;
        }
    }
}
