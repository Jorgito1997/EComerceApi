using Application.MainModule;
using Infrastructure.Security;
using Infrastructure.Services;
using Infrastructure.Security.Persistence;
using Microsoft.EntityFrameworkCore;
using Presentation.WebApi;
using Infrastructure.Security.Persistence.InitialData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApplicationServices();
builder.Services.AddWebApiServices(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.AddSecurityServices(builder.Configuration);
builder.Services.AddInfrestucureServices();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

var supportedCultures = new[] { "es" };
var localizationOptions = new RequestLocalizationOptions().SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
app.UseRequestLocalization(localizationOptions);

app.UseRouting();

//if (builder.Environment.IsDevelopment())
{
    app.UseCors("AllowAll"); // <-- Asegúrate de que esta línea esté aquí
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var serviceProvider = scope.ServiceProvider;
    try
    {
        if (serviceProvider == null) throw new ArgumentNullException();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        if (context == null) throw new InvalidOperationException();
        if(context.Database.GetPendingMigrations().Any()) context.Database.Migrate();

        SeedData.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred seeding the DB.");
    }
}

app.Run();
