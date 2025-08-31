using Application.MainModule.Common.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Infrastructure.Services.EncryptServices;
using Infrastructure.Services.EmailServices;
using Infrastructure.Services.EmailServices.Helpers;
using Infrastructure.Services.EmailServices.Common.Helpers;


namespace Infrastructure.Services
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddInfrestucureServices(this IServiceCollection services)
        {
            services.AddTransient<IEncryptService,EncryptService>();
            services.AddTransient<ITemplateHelper, TemplateHelper>();
            services.AddTransient<IEmailService, EmailService>();
       

            return services;
        }
    }
}
