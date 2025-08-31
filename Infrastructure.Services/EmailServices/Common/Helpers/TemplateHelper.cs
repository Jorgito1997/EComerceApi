using Infrastructure.Services.EmailServices.Common.Enums;
using Infrastructure.Services.EmailServices.Helpers;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Services.EmailServices.Common.Helpers
{
    public class TemplateHelper : ITemplateHelper
    {
        private readonly IWebHostEnvironment _environment;

        public TemplateHelper(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> ResolveTemplate(TemplateType template, dynamic obj)
        {
            var templatePath = $"{_environment.WebRootPath}/Templates/Emails/{template.ToString()}.html";
            using (var reader = File.OpenText(templatePath))
            {
                var html = reader.ReadToEnd();
                var model = (Dictionary<string, string>)GetModelValues(obj);
                foreach (var (key, value) in model) html = html.Replace($"[{key}]", value);
                return html;
            }
        }

        private Dictionary<string, string> GetModelValues(dynamic source)
        {
            Type myType = source.GetType();
            IList<PropertyInfo> props = new List<PropertyInfo>(myType.GetProperties());
            var result = new Dictionary<string, string>();
            foreach (var prop in props) result.Add(prop.Name, prop.GetValue(source, null));
            return result;
        }
    }
}
