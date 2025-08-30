using Course.Registration.Data;
using Course.Registration.Data.Repository;
using Course.Registration.Services.Services;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<CoursesService>();
builder.Services.AddScoped<CourseRepository>();

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<RegistrationDBContext>(options =>
    options.UseSqlServer(connectionString));

//builder.Services.AddHttpClient<CoursesService>();
//builder.Services.AddHttpClient<CourseRepository>();

builder.Services.AddEndpointsApiExplorer()
            .AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        policy =>
        {
            policy.WithOrigins(allowedOrigins!)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();
app.UseCors("AllowSpecificOrigins");
app.MapControllers();
app.MapGet("/", () => "Hello EF Core!");
app.Run();

