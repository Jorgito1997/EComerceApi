using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Currencies.Commands.Delete
{
    public record DeleteCurrencyCommand : IRequest
    {
        public int? Id { get; set; }
    }

    public class DeleteCurrencyCommandHandler : IRequestHandler<DeleteCurrencyCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteCurrencyCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<Unit> Handle(DeleteCurrencyCommand request, CancellationToken cancellationToken)
        {
            var item = _context.Currencies.FirstOrDefault(x => x.Id == request.Id);
            if (item == null) throw new NotFoundException(nameof(item), request.Id);

            item.Active = false;

            _context.Currencies.Remove(item);

            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
