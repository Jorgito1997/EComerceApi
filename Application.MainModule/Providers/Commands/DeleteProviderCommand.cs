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
    public class DeleteProviderCommand : IRequest
    {
        public int Id { get; set; }
    }
    public class DeleteProviderCommandHandler : IRequestHandler<DeleteProviderCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteProviderCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(DeleteProviderCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Providers.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (item != null)
            {
                _context.Providers.Remove(item);
            }

            await _context.SaveChangesAsync();

            return Unit.Value;
        }
    }
}
