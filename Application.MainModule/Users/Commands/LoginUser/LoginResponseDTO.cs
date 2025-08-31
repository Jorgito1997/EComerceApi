namespace Application.MainModule.Users.Commands.LoginUser
{
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public DateTime TokenExpirationDate { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

    }
}
