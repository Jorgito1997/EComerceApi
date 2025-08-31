using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.MainModule.Configuration.Commands.UpdateConfiguration
{
    public record UpdateConfigurationCommand: IRequest<int>
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
        public string? TypeOf { get; set; }
        public string? Description { get; set; }
        public bool IsEncrypted { get; set; } = false;
    }

    public class UpdateConfigurationCommandHandler : IRequestHandler<UpdateConfigurationCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEncryptService _encryptService;

        public UpdateConfigurationCommandHandler(
            IApplicationDbContext context,
            IMapper mapper,
            IEncryptService encryptService)
        {
            this._context = context;
            this._mapper = mapper;
            this._encryptService = encryptService;
        }

        public async Task<int> Handle(UpdateConfigurationCommand request, CancellationToken cancellationToken)
        {
            var configuration = await _context.Configurations.FirstOrDefaultAsync(x => x.Id == request.Id);
            if(configuration == null)
                throw new NotFoundException(nameof(Domain.MainModule.Configuration.Configuration), request.Id);
            configuration = _mapper.Map(request, configuration);
            if (request.IsEncrypted)
            {
                configuration.Value = await _encryptService.Encrypt(configuration.Value);
            }
            await _context.SaveChangesAsync(cancellationToken);
            return configuration.Id;
        }
    }
} 
