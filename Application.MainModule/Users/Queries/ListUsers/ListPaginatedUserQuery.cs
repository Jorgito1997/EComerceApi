using Application.MainModule.Common.Mappings;
using Application.MainModule.Common.Models;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.MainModule.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.MainModule.Users.Queries.ListUsers
{
    public record ListPaginatedUserQuery:IRequest<PaginatedList<ApplicationUserDto>>
    {
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }

    public class ListPaginatedUsersQueryHandler : IRequestHandler<ListPaginatedUserQuery, PaginatedList<ApplicationUserDto>> {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;

        public ListPaginatedUsersQueryHandler(
            UserManager<ApplicationUser> userManager,
            IMapper mapper
            )
        {
            this._userManager = userManager;
            this._mapper = mapper;
        }

        public async Task<PaginatedList<ApplicationUserDto>> Handle(ListPaginatedUserQuery request, CancellationToken cancellationToken)
        {
           return await _userManager.Users.Where(x => x.LockoutEnabled == false).ProjectTo<ApplicationUserDto>(_mapper.ConfigurationProvider)
                .PaginatedListAsync(request.PageNumber, request.PageSize);
        }
    }
}
