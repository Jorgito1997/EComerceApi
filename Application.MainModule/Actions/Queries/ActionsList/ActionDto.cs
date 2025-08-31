using Application.MainModule.Common.Models;

namespace Application.MainModule.Actions.Queries.ActionsList
{
    public class ActionDto : BaseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
