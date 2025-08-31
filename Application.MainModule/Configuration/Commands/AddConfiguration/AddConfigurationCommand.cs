using Application.MainModule.Common.Interfaces;
using AutoMapper;
using Domain.MainModule.Configuration;
using MediatR;


namespace Application.MainModule.Configuration.Commands.AddConfiguration
{
    public record AddConfigurationCommand: IRequest<int>
    {
        public string Key { get; set; }
        public string Value { get; set; } 
        public ConfigurationType Type { get; set; }
        public string? TypeOf { get; set; }
        public string? Description { get; set; }
        public bool IsEncrypted { get; set; }
    }

    public class AddConfigurationHandler : IRequestHandler<AddConfigurationCommand, int>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;
        private readonly IEncryptService _encryptService;

        public AddConfigurationHandler(
           IApplicationDbContext context,
           IMapper mapper,
           IEncryptService encryptService)
        {
            this._context = context;
            this._mapper = mapper;
            this._encryptService = encryptService;
        }

        public async Task<int> Handle(AddConfigurationCommand request, CancellationToken cancellationToken)
        {
            var configuration = _mapper.Map<Domain.MainModule.Configuration.Configuration>(request);
            if (request.IsEncrypted)
            {
                configuration.Value = await _encryptService.Encrypt(configuration.Value);
            }
                        
            _context.Configurations.Add(configuration);
            await _context.SaveChangesAsync();
            return configuration.Id;
        }
    }
}
