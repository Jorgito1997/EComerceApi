namespace Domain.MainModule.Entities.Business
{
    public class Action
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Permission> Permissions { get; set; }
    }
}