using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Entities.Business;
using MediatR;

namespace Application.MainModule.Modules.Commands.Delete
{
    public class DeleteModuleCommandHandler : IRequestHandler<DeleteModuleCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteModuleCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteModuleCommand request, CancellationToken cancellationToken)
        {
            var module = _context.Modules.FirstOrDefault(x => x.Id == request.Id);
            if (module == null) throw new NotFoundException(nameof(Module), request.Id);

            _context.Modules.Remove(module);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}