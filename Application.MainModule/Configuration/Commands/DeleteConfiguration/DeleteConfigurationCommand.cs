using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Configuration.Commands.DeleteConfiguration
{
    public record DeleteConfigurationCommand(int Id): IRequest;

    public class DeleteConfigurationCommandHandler : IRequestHandler<DeleteConfigurationCommand>
    {
        private readonly IApplicationDbContext _context;

        public DeleteConfigurationCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }
        public async Task<Unit> Handle(DeleteConfigurationCommand request, CancellationToken cancellationToken)
        {
            var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Id == request.Id);
            if(configuration == null)
                throw new NotFoundException(nameof(Domain.MainModule.Configuration.Configuration), request.Id);
            _context.Configurations.Remove(configuration);
            await _context.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }


}
