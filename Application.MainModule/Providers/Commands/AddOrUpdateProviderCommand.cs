using Application.MainModule.Common.Interfaces;
using Application.MainModule.Providers.Dtos;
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
    public record AddOrUpdateProviderCommand : IRequest<ProviderDto>
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; } // Valor de compra
        public string Email { get; set; } // Precio de venta  
        public string Factory { get; set; }
        public string WebSite { get; set; }
        public string Info { get; set; }
    }

    public class AddOrUpdateProviderCommandHandler : IRequestHandler<AddOrUpdateProviderCommand, ProviderDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateProviderCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<ProviderDto> Handle(AddOrUpdateProviderCommand request, CancellationToken cancellationToken)
        {
            var item = await _context.Providers.FirstOrDefaultAsync(x => x.Id == request.Id);

            ProviderDto dto = new ProviderDto()
            {
                Name = request.Name,
                Description = request.Description,
                PhoneNumber = request.PhoneNumber,
                Email = request.Email,
                Factory = request.Factory,
                WebSite = request.WebSite,
                Info = request.Info,
            };

            if (item == null)
            {
                item = new Provider()
                {
                    Name = request.Name,
                    Description = request.Description,
                    PhoneNumber = request.PhoneNumber,
                    Email = request.Email,
                    Empresa = request.Factory,
                    Web = request.WebSite,
                    Info = request.Info
                };

                _context.Providers.Add(item);

                await _context.SaveChangesAsync();

                dto.Id = item.Id;
            }
            else
            {
                item.Name = request.Name;
                item.Description = request.Description;
                item.PhoneNumber = request.PhoneNumber;
                item.Email = request.Email;
                item.Empresa = request.Factory;
                item.Web = request.WebSite;
                item.Info = request.Info;
            }

            await _context.SaveChangesAsync();

            return dto;
        }
    }
}
