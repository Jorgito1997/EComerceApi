using Application.MainModule.Common.Exceptions;
using Application.MainModule.Common.Interfaces;
using Domain.MainModule.Configuration;
using Infrastructure.Security.Persistence;
using Infrastructure.Services.EmailServices.Common.Enums;
using Infrastructure.Services.EmailServices.Helpers;
using Infrastructure.Services.Resources;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using MimeKit;
using MimeKit.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.EmailServices
{
    public class EmailService : IEmailService
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly ITemplateHelper _templateHelper;
        private readonly IEncryptService _encryptService;
        private readonly IRequestService _requestService;
        private string _server;
        private string _from;
        private string _host;
        private string _port;
        private string _user;
        private string _password;


       

        public EmailService(
            ApplicationDbContext context,
            IStringLocalizer<SharedResources> localizer,
            ITemplateHelper templateHelper,
            IEncryptService encryptService,
            IRequestService requestService
            )
        {
            this._context = context;
            this._localizer = localizer;
            this._templateHelper = templateHelper;
            this._encryptService = encryptService;
            this._requestService = requestService;
            this.InitializeService();


        }

        private async void InitializeService() {

            //_server = _requestService.GetServerBaseUrl();

            //_from = (await _context.Configurations.FirstOrDefaultAsync(x => x.Type == ConfigurationType.Email && x.Key == "From")).Value.ToString();
            //if (_from == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {1} has not been configured for the {2} service", "From", "Email"));

            //_host = (await _context.Configurations.FirstOrDefaultAsync(x => x.Type == ConfigurationType.Email && x.Key == "Host")).Value.ToString();
            //if (_from == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {1} has not been configured for the {2} service", "Host", "Email"));

            //_port = (await _context.Configurations.FirstOrDefaultAsync(x => x.Type == ConfigurationType.Email && x.Key == "Port")).Value.ToString();
            //if (_port == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {1} has not been configured for the {2} service", "Port", "Email"));

            //var userT = await _context.Configurations.FirstOrDefaultAsync(x => x.Type == ConfigurationType.Email && x.Key == "User");
            //if (userT == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {1} has not been configured for the {2} service", "User", "Email"));

            //var passT = await _context.Configurations.FirstOrDefaultAsync(x => x.Type == ConfigurationType.Email && x.Key == "Password");
            //if (passT == null) throw new UnconfiguredServiceExecption(
            //    string.Format("The parameter {1} has not been configured for the {2} service", "Password", "Email"));

            //_user = userT.IsEncrypted ? await _encryptService.Decrypt(userT.Value) : userT.Value;
            //_password = passT.IsEncrypted ? await _encryptService.Decrypt(passT.Value) : passT.Value;
        }

        public Task ContactUs(string email, string displayName, string query)
        {
            throw new NotImplementedException();
        }

        public Task Send(int userId)
        {
            throw new NotImplementedException();
        }

        public async Task SendAccountConfirmation(string email, string displayName, string callbackUrl)
        {
            
            var emailBody = await _templateHelper.ResolveTemplate(TemplateType.ConfirmEmail,
               new
               {
                   title = _localizer["ConfirmEmailTitle"],
                   subtitle = _localizer["ConfirmEmailSubtitle"],
                   callback = callbackUrl,
                   button = _localizer["ConfirmEmailButton"],
                   server_url = _server,

               });

            var newEmail = new MimeMessage();
            newEmail.To.Add(MailboxAddress.Parse(email));
            newEmail.From.Add(MailboxAddress.Parse(_from));
            newEmail.Subject = _localizer["ConfirmEmailTitle"];
            newEmail.Body = new TextPart(TextFormat.Html) { Text = emailBody };
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect(_host, Int32.Parse(_port), SecureSocketOptions.StartTls);
                }
                catch (Exception ex) {
                    throw new EmailServiceSocketException();
                }

                try {
                    client.Authenticate(_user, _password);
                }
                catch (Exception ex)
                {
                    throw new UnconfiguredServiceExecption("Authentication failure in email service");
                }

                client.Send(newEmail);
            }
        }

        public Task SendNotification(string email, string subject, string emailBody)
        {
            throw new NotImplementedException();
        }

        public async Task SendResetPasswordToken(string email, string callbackUrl)
        {
            var emailBody = await _templateHelper.ResolveTemplate(TemplateType.ResetPassword,
              new
              {
                  title = _localizer["ResetPasswordTemplateTitle"],
                  subtitle = _localizer["ResetPasswordSubtitle"],
                  callback = callbackUrl,
                  button = _localizer["ResetPasswordTemplateButton"],
                  server_url = _server,

              });

            var newEmail = new MimeMessage();
            newEmail.To.Add(MailboxAddress.Parse(email));
            newEmail.From.Add(MailboxAddress.Parse(_from));
            newEmail.Subject = _localizer["ResetPasswordTemplateTitle"];
            newEmail.Body = new TextPart(TextFormat.Html) { Text = emailBody };
            using (var client = new SmtpClient())
            {
                try
                {
                    client.Connect(_host, Int32.Parse(_port), SecureSocketOptions.StartTls);
                }
                catch (Exception ex)
                {
                    throw new EmailServiceSocketException();
                }

                try
                {
                    client.Authenticate(_user, _password);
                }
                catch (Exception ex)
                {
                    throw new UnconfiguredServiceExecption("Authentication failure in email service");
                }

                client.Send(newEmail);
            }
        }
    }
}
