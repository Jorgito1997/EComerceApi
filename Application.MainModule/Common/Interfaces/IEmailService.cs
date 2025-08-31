namespace Application.MainModule.Common.Interfaces
{
    public interface IEmailService
    {
        Task Send(int userId);
        Task SendAccountConfirmation(string email, string displayName, string callbackUrl);
        Task SendResetPasswordToken(string email, string callbackUrl);
        Task ContactUs(string email, string displayName, string query);
        Task SendNotification(string email, string subject, string emailBody);
      
    }
}
