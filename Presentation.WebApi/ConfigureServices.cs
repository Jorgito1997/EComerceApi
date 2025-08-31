using Microsoft.OpenApi.Models;
using Presentation.WebApi.Filters;
using Presentation.WebApi.Resources;
using System.Reflection;
using Application.MainModule.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Presentation.WebApi.Services;

namespace Presentation.WebApi
{
    public static class ConfigureServices
    {
        public static IServiceCollection AddWebApiServices(this IServiceCollection services, IConfiguration configuration, bool development = true)
        {
            services.AddControllersWithViews(options =>
              options.Filters.Add<ApiExceptionFilterAttribute>());

            services.AddMvc().AddDataAnnotationsLocalization(options => {
                options.DataAnnotationLocalizerProvider = (type, factory) =>
                    factory.Create(typeof(SharedResources));
            });

            services.AddTransient<IRequestService, RequestService>();

            //services.AddCors(opciones =>
            //{
            //    opciones.AddDefaultPolicy(builder =>
            //    {
            //        builder.AllowAnyOrigin()
            //            .AllowAnyMethod()
            //            .AllowAnyHeader();
            //    });
            //});

            //if (development)
            {
                services.AddCors(options =>
                {
                    options.AddPolicy("AllowAll", builder =>
                        builder.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader());
                });
            }


            services.AddSwaggerGen(c =>
            {
                var swaggerConfig = configuration.GetSection("Swagger");
              
                c.SwaggerDoc(swaggerConfig.GetSection("Version").Value, new OpenApiInfo
                {
                    Title = swaggerConfig.GetSection("Title").Value,
                    Version = swaggerConfig.GetSection("Version").Value,
                    Description = swaggerConfig.GetSection("Description").Value,
                    Contact = new OpenApiContact
                    {
                        Name = swaggerConfig.GetSection("ContactName").Value,
                        Email = swaggerConfig.GetSection("ContactEmail").Value
                    }
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,

                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] { }
                        }
                    });

                var fileXML = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var pathXML = Path.Combine(AppContext.BaseDirectory, fileXML);
                c.IncludeXmlComments(pathXML);

              


            });

            return services;
        }
    }
}
