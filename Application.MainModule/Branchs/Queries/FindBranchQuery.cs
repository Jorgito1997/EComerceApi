using Application.MainModule.Branchs.Dtos;
using Application.MainModule.Common.Interfaces;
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
    public record FindBranchQuery : IRequest<BranchData>
    {
        public int ?UserId { get; set; }
        public int ?BranchId { get; set; }
    }

    public class FindBranchQueryHandler : IRequestHandler<FindBranchQuery, BranchData>
    {
        private readonly IApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public FindBranchQueryHandler(IApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<ApplicationRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }


        public async Task<BranchData> Handle(FindBranchQuery request, CancellationToken cancellationToken)
        {
            
            //var rols = await _userManager.GetRolesAsync(user);

            if (request.UserId.HasValue) {
                var user = await _userManager.FindByIdAsync(request.UserId.ToString());
                if (user != null)
                {
                    var res = _context.Branches.Where(x => x.Id == user.BranchId).FirstOrDefault();
                    if (res != null)
                    {
                        return new BranchData()
                        {
                            Id = res.Id,
                            Icon = res.Icon,
                            Name = res.Name,
                            Code = res.Code
                        };
                    }
                }
            } else if (request.BranchId.HasValue)
            {
                var res = _context.Branches.Where(x => x.Id == request.BranchId.Value).FirstOrDefault();
                if (res != null)
                {
                    return new BranchData()
                    {
                        Id = res.Id,
                        Icon = res.Icon,
                        Name = res.Name,
                        Code = res.Code
                    };
                }
            }

            return null;
        }
    }
}
