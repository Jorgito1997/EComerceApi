using Application.MainModule.Common.Interfaces;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;

namespace Application.MainModule.Actions.Queries.ActionsList
{
    public class GetActionsListQuery : IRequest<IEnumerable<ActionDto>>
    {
    }

    public class GetActionsListQueryHandler : IRequestHandler<GetActionsListQuery, IEnumerable<ActionDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetActionsListQueryHandler(IApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ActionDto>> Handle(GetActionsListQuery request, CancellationToken cancellationToken)
        {
            return _context.Actions.Select(a => new ActionDto()
            {
                Id = a.Id,
                Name = a.Name
            }).ToList();
        }
    }
}