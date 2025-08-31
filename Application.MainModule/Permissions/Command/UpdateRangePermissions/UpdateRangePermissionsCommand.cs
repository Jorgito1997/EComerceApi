using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Entities.Business;
using MediatR;

namespace Application.MainModule.Permissions.Command.UpdateRangePermissions
{
    public class UpdateRangePermissionsCommand :IRequest
    {
        public int ModuleId { get; set; }
        public IEnumerable<int> Actions { get; set; } = Enumerable.Empty<int>();
    }

    public class UpdateRangePermissionsCommandHandler : IRequestHandler<UpdateRangePermissionsCommand>
    {
        private readonly IApplicationDbContext _context;

        public UpdateRangePermissionsCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(UpdateRangePermissionsCommand request, CancellationToken cancellationToken)
        {
            var module = _context.Modules.FirstOrDefault(x => x.Id == request.ModuleId);
            if(module == null) return Unit.Value;

            var actions = _context.Actions.Where(x => request.Actions.Any(a => a == x.Id)).ToList();

            var permissionsToDelete =
                _context.Permissions.AsEnumerable()
                    .Where(x => x.ModuleId == module.Id)
                    .Where(x => actions.Any(a => a.Id == x.ActionId) == false)
                    .ToList();
            if (permissionsToDelete.Any())
            {
                _context.Permissions.RemoveRange(permissionsToDelete);
                await _context.SaveChangesAsync(cancellationToken);
            }

            foreach (var action in actions)
            {
                var permission =
                    _context.Permissions.FirstOrDefault(x => x.ModuleId == module.Id && x.ActionId == action.Id);
                if (permission == null)
                {
                    permission = new Permission
                    {
                        ActionId = action.Id, 
                        ModuleId = module.Id,
                        Code = $"{module.Code}.{action.Name}"
                    };
                    _context.Permissions.Add(permission);
                }
                else
                {
                    permission.Code = $"{module.Code}.{action.Name}";
                    _context.Permissions.Update(permission);
                }

                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}
