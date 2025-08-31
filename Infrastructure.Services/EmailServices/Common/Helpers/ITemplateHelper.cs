using Infrastructure.Services.EmailServices.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.EmailServices.Helpers
{
    public interface ITemplateHelper
    {
        Task<string> ResolveTemplate(TemplateType template, dynamic obj);
    }
}
