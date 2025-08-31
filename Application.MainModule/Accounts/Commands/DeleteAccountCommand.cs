using Application.MainModule.Accounts.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Warehouses.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Accounts.Commands
{
    public class DeleteAccountCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteAccountCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Accounts.FirstOrDefaultAsync(x => x.Id == request.Id);


            if (item != null)
            {
                item.Active = false;
                await _context.SaveChangesAsync();
            }

            return Unit.Value;
        }
    }
}
