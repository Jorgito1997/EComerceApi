using Application.MainModule.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.MainModule.Users.Queries.ListUsers
{
    public record ListUserQuery : IRequest<List<ApplicationUserDto>>
    {
        public int BranchId { get; set; }
    }

    public class ListUsersQueryHandler : IRequestHandler<ListUserQuery, List<ApplicationUserDto>>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public ListUsersQueryHandler(
            UserManager<ApplicationUser> userManager,
            IMapper mapper
            )
        {
            this._userManager = userManager;
            this._mapper = mapper;
        }

        public async Task<List<ApplicationUserDto>> Handle(ListUserQuery request, CancellationToken cancellationToken)
        {
            var users = _userManager.Users.Where(x => x.LockoutEnabled == false && x.BranchId == request.BranchId).ToList(); // Materializamos la consulta primero

            var userDtos = new List<ApplicationUserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user); // Esperamos correctamente la operación async

                userDtos.Add(new ApplicationUserDto()
                {
                    Id = user.Id,
                    Email = user.Email,
                    FirtsName = user.FirtsName, // Nota: ¿Debería ser "FirstName"?
                    LastName = user.LastName,
                    Rols = roles.ToList() // Convertimos a lista si es necesario
                });
            }

            return userDtos;
        }
    }
}
