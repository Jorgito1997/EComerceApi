namespace Application.MainModule.Users.Queries.ListUsers
{
    public class ApplicationUserDto
    {
        public int Id { get; set; }
        public string FirtsName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public List<string> Rols { get; set; }
    }
}
