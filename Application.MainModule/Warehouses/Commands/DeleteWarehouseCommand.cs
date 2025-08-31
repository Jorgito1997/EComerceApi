using Application.MainModule.Common.Interfaces;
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
    public class DeleteWarehouseCommand : IRequest
    {
        public int Id { get; set; }
    }
    public class DeleteWarehouseCommandandler : IRequestHandler<DeleteWarehouseCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteWarehouseCommandandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(DeleteWarehouseCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (item != null)
            {
                item.Active = false;
            }

            await _context.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
