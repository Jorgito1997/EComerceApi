using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Entities.Business;
using MediatR;

namespace Application.MainModule.Permissions.Command.Delete
{
    public class DeletePermissionCommand : IRequest
    {
        public int Id { get; set; }
    }

    public class DeletePermissionCommandHandler : IRequestHandler<DeletePermissionCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeletePermissionCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeletePermissionCommand request, CancellationToken cancellationToken)
        {
            var permission = _context.Permissions.FirstOrDefault(x=> x.Id == request.Id);
            if (permission == null) throw new NotFoundException(nameof(Permission), request.Id);

            _context.Permissions.Remove(permission);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
