using Application.MainModule.Branchs.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Customers.Commands.AddOrUpdate;
using Application.MainModule.Customers.Dtos;
using Domain.MainModule.Entities.Business;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Application.MainModule.Branchs.Commands
{
    public record AddOrUpdateBranchCommand : IRequest<BranchDto>
    {
        public string Code { get; set; }
        public int ? Id { get; set; }
        public int ? ParentBranchId { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Icon { get; set; }
    }

    public class AddOrUpdateBranchCommandHandler : IRequestHandler<AddOrUpdateBranchCommand, BranchDto>
    {
        private readonly IApplicationDbContext _context;

        public AddOrUpdateBranchCommandHandler(IApplicationDbContext context)
        {
            this._context = context;
        }

        public async Task<BranchDto> Handle(AddOrUpdateBranchCommand request, CancellationToken cancellationToken)
        {
            Branch branch = null;

            BranchDto dto = new BranchDto()
            {
                Address = request.Address,
                Name = request.Name,
                Phone = request.Phone,
                Email = request.Email,
                Icon = request.Icon,
                Code = request.Code
            };

            if (request.Id.HasValue)
            {
                branch = _context.Branches.Where(x => x.Id == request.Id.Value && x.Code == request.Code).FirstOrDefault();
            }

            if (branch == null)
            {
                branch = new Branch()
                {
                    Active = true,
                    Address = request.Address,
                    Name = request.Name,
                    Phone = request.Phone,
                    Email = request.Email,
                    Icon = request.Icon,
                    ParentBranchId = request.ParentBranchId.HasValue ? request.ParentBranchId.Value : null,
                    Country = "Cuba",
                    State = "Habana",
                    City = "Habana",
                    Code = request.Code
                };
                _context.Branches.Add(branch);

            } else
            {
                branch.Address = request.Address;
                branch.Name = request.Name;
                branch.Phone = request.Phone;
                branch.Email = request.Email;
                branch.Icon = request.Icon;
            }

            await _context.SaveChangesAsync();

            if (branch != null)
            {
                dto.Id = branch.Id; 
            }
            
            return dto;
        }
    }
}
