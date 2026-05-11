using Microsoft.EntityFrameworkCore;
using Project.Mapping;
using Project.Services;
using Serilog;
using System.Text.Json.Serialization;
using UserRegistrationSystem.WebApi.Data;
using UserRegistrationSystem.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);



// =======================
// SERILOG
// =======================

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("Logs/log.txt")
    .CreateLogger();

builder.Host.UseSerilog();



// =======================
// DATABASE
// =======================

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});



// =======================
// AUTOMAPPER
// =======================

builder.Services.AddAutoMapper(typeof(MapperProfile));



// =======================
// SERVICES
// =======================

builder.Services.AddScoped<IUserService, UserService>();



// =======================
// CONTROLLERS
// =======================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles;
    });



// =======================
// SWAGGER
// =======================

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();



// =======================
// CORS
// =======================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});



var app = builder.Build();



// =======================
// MIDDLEWARE
// =======================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}



// HTTPS muammo bersa comment qiling
// app.UseHttpsRedirection();



// =======================
// CORS
// =======================

app.UseCors("AllowAll");



app.UseAuthorization();



// =======================
// CONTROLLERS
// =======================

app.MapControllers();



app.Run();