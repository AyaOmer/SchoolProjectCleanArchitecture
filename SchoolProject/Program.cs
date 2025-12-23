using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SchoolProject.Core;
using SchoolProject.Core.Middleware;
using SchoolProject.Infrastructure;
using SchoolProject.Infrastructure.Persistence;
using SchoolProject.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
// Register services
builder.Services.AddControllers();
//connection to database
builder.Services.AddDbContext<AppDbContext>(option =>
{
    option.UseSqlServer(builder.Configuration.GetConnectionString("conn"));
});
#region Dpendancy iNJUCTion
builder.Services.AddInfrastructureDependencies().AddServiceDependencies()
.AddCoreDependencies();
#endregion


#region CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin();
                          policy.AllowAnyHeader();
                          policy.AllowAnyMethod();
                      });
});
#endregion



#region  Localization
builder.Services.AddLocalization(opt =>
  {
      opt.ResourcesPath = "";
  });
builder.Services.Configure<RequestLocalizationOptions>(option =>
{
    List<CultureInfo> supportedCulures = new List<CultureInfo>
    {
            new CultureInfo("en-US"),

            new CultureInfo("ar-EG")
    };
    option.DefaultRequestCulture = new RequestCulture("ar-EG");
    option.SupportedCultures = supportedCulures;
    option.SupportedUICultures = supportedCulures;

});
#endregion
var app = builder.Build();
#region  Localization
var option = app.Services.GetService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(option.Value);
#endregion

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors(MyAllowSpecificOrigins);

app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseHttpsRedirection();
app.MapControllers(); // <-- Don't forget this if you use controllers

app.Run();
