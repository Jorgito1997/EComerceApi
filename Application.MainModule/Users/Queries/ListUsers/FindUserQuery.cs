using Application.MainModule.Common.Interfaces;
using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Application.MainModule.Users.Queries.ListUsers
{
    public record FindUserQuery : IRequest<List<ApplicationUserDto>>
    {
        public string? rolName { get; set; }
        public string? Name { get; set; }
        public int? Id { get; set; }
    }

    public class ListTecnicosQueryHandler : IRequestHandler<FindUserQuery, List<ApplicationUserDto>> {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public ListTecnicosQueryHandler(
            UserManager<ApplicationUser> userManager,
            IMapper mapper
            )
        {
            this._userManager = userManager;
            this._mapper = mapper;
        }

        //public async Task<List<ApplicationUserDto>> Handle(ListUsersByRolQuery request, CancellationToken cancellationToken)
        //{
        //    var users = await _userManager.GetUsersInRoleAsync(request.rolName);

        //    var res = users.Select(x => new ApplicationUserDto()
        //    {
        //        Id = x.Id,
        //        Email = x.Email,
        //        FirtsName = x.FirtsName,
        //        LastName = x.LastName
        //    });

        //    if (request.Name == null)
        //    {
        //        return res.ToList();
        //    }  else
        //    {
        //        return res.Where(x => (x.FirtsName.Contains(request.Name)) || (x.LastName.Contains(request.Name))).ToList();
        //    }
        //}

        public async Task<List<ApplicationUserDto>> Handle(FindUserQuery request, CancellationToken cancellationToken)
        {
            if (request.Id != null)
            {
                var res2 = await _userManager.Users.ProjectTo<ApplicationUserDto>(_mapper.ConfigurationProvider).ToListAsync();
                return res2.Where(x => x.Id == request.Id).ToList();
            }
            else
            {
                if (request.Name != null)
                {
                    var res = await _userManager.Users.ProjectTo<ApplicationUserDto>(_mapper.ConfigurationProvider).ToListAsync();
                    return res.Where(x => (x.FirtsName.Contains(request.Name)) || (x.LastName.Contains(request.Name))).ToList();
                }
                else
                {
                    var res = await _userManager.Users.ProjectTo<ApplicationUserDto>(_mapper.ConfigurationProvider).ToListAsync();
                    return res.ToList();
                }
            }
        }
    }
}
