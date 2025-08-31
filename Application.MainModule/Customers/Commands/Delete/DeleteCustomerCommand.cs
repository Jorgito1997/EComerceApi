using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Customers.Commands.Delete
{
    public record DeleteCustomerCommand : IRequest
    {
        public int? Id { get; set; }
    }

    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteCustomerCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            var item = _context.Customers.FirstOrDefault(x => x.Id == request.Id);
            if (item == null) throw new NotFoundException(nameof(Domain.MainModule.Entities.Business.Customer), request.Id);

            item.Active = false;
            //_context.Customers.Remove(item);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
