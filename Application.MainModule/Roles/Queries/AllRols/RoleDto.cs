namespace Application.MainModule.Roles.Queries.AllRols
{
    public class RoleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public string Description { get; set; } = string.Empty;
    }

    public class RolePermissionDto
    {
        public int Id { get; set; }

    }


}
