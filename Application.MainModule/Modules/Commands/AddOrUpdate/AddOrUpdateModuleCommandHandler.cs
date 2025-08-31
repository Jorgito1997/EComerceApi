using Application.MainModule.Common.Interfaces;
using Application.MainModule.Modules.Queries.ModulesList;
using Application.MainModule.Permissions.Command.UpdateRangePermissions;
using AutoMapper;
using Domain.MainModule.Entities.Business;
using MediatR;

namespace Application.MainModule.Modules.Commands.AddOrUpdate
{
    public class AddOrUpdateModuleCommandHandler : IRequestHandler<AddOrUpdateModuleCommand, ModuleDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public AddOrUpdateModuleCommandHandler(IApplicationDbContext context, IMapper mapper, IMediator mediator)
        {
            _context = context;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<ModuleDto> Handle(AddOrUpdateModuleCommand request, CancellationToken cancellationToken)
        {
            var module = _context.Modules.FirstOrDefault(x => x.Id == request.Id);


            if (module == null)
            {
                module = _mapper.Map<Module>(request);
                _context.Modules.Add(module);
            }
            else
            {
                module.Icon = request.Icon;
                module.Name = request.Name;
                module.Route = request.Route;
                module.ParentModuleId = request.ParentModuleId;
                module.Code = request.Code;

                _context.Modules.Update(module);
            }

            await _context.SaveChangesAsync(cancellationToken);
            await _mediator.Send(new UpdateRangePermissionsCommand { ModuleId = module.Id, Actions = request.Actions },
                cancellationToken);

            return _mapper.Map<ModuleDto>(module);
        }
    }
}