using MediatR;

namespace Application.MainModule.Modules.Commands.Delete
{
    public class DeleteModuleCommand : IRequest
    {
        public int Id { get; set; }
    }
}