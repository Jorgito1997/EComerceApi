using Application.MainModule.Common.Interfaces;
using Application.MainModule.Customers.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Customers.Commands.AddOrUpdate
{
    public record AddOrUpdateCustomerCommand : IRequest<CustomerDto>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? DNI { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? PhoneNumber { get; set; }
        public string? PhonePrefix { get; set; }
        public List<PhoneNumberDto>? PhoneNumbers { get; set; }
    }

    public class AddOrUpdateCustomerCommandHandler : IRequestHandler<AddOrUpdateCustomerCommand, CustomerDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateCustomerCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<CustomerDto> Handle(AddOrUpdateCustomerCommand request, CancellationToken cancellationToken)
        {
            var customer = (request.Id == null || request.Id == 0) ? null : await _context.Customers.FirstOrDefaultAsync(x => x.Id == request.Id);

            if (customer == null) {
                customer = new Customer()
                {
                    Name = request.Name,
                    DNI = request.DNI,
                    Email = request.Email,
                    Address = request.Address,
                    PhoneNumber = request.PhoneNumber,
                    PhonePrefix = request.PhonePrefix,
                };

                _context.Customers.Add(customer);

                await _context.SaveChangesAsync();

                return new CustomerDto()
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Address = customer.Address,
                    PhoneNumber = customer.PhoneNumber,
                    DNI = customer.DNI,
                    Email = customer.Email,
                    PhonePrefix = customer.PhonePrefix,
                };

            } else
            {
                customer.Name = request.Name;
                customer.DNI = request.DNI;
                customer.Email = request.Email;
                customer.Address = request.Address;
                customer.PhoneNumber = request.PhoneNumber;
                customer.PhonePrefix = request.PhonePrefix;

                await _context.SaveChangesAsync();
            }

            await _context.SaveChangesAsync();

            return new CustomerDto()
            {
                Id = customer.Id,
                Name = customer.Name,
                Address = customer.Address,
                PhoneNumber = customer.PhoneNumber,
                DNI = customer.DNI,
                Email = customer.Email,
                PhonePrefix = customer.PhonePrefix,
            };
        }
    }
}
