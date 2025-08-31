using Application.MainModule.Branchs.Dtos;
using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Models;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Branchs.Queries
{
    public record AllBranchsQuery : IRequest<List<BranchDto>>
    {
        public int UserId { get; set; }
    }

    public class AllBranchsQueryHandler : IRequestHandler<AllBranchsQuery, List<BranchDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public AllBranchsQueryHandler(IApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task<List<BranchDto>> Handle(AllBranchsQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            var rols = await _userManager.GetRolesAsync(user);

            string rolName = rols.FirstOrDefault();

            bool isSuperAdmin = rolName.ToLower().Contains("principal");

            if (isSuperAdmin)
            {
                return await _context.Branches.Select(x => new BranchDto()
                {
                    Id = x.Id,
                    Name = x.Name,
                    Address = x.Address,
                    Email = x.Email,
                    Phone = x.Phone,
                    Icon = x.Icon,
                    Code = x.Code
                }).ToListAsync();
            }

            return new List<BranchDto>();
        }
    }
}
