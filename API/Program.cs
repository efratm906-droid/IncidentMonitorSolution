using BL.Services;
using DAL;
using DAL.Repositories;
using DTO;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// הגדרת Controllers והתעלמות ממעגלי הפניה בנתוני JSON
builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles);

// חיבור למסד הנתונים דרך שכבת DAL
builder.Services.AddDbContext<MonitorContext>();

// רישום שכבות DAL ו-BL להזרקת תלויות
builder.Services.AddScoped<IncidentDAL>();
builder.Services.AddScoped<IncidentBL>();
builder.Services.AddScoped<EngineerDAL>();
builder.Services.AddScoped<EngineerBL>();
builder.Services.AddScoped<ServiceDAL>();
builder.Services.AddScoped<ServiceBL>();
builder.Services.AddScoped<EndpointDAL>();
builder.Services.AddScoped<EndpointBL>();
builder.Services.AddScoped<HealthCheckDAL>();
builder.Services.AddScoped<HealthCheckBL>();
builder.Services.AddScoped<IncidentUpdateDAL>();
builder.Services.AddScoped<IncidentUpdateBL>();
builder.Services.AddScoped<NotificationChannelDAL>();
builder.Services.AddScoped<NotificationChannelBL>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// הגדרת CORS לאפשר חיבור מצד React
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors();
app.UseAuthorization();
app.MapControllers();

app.Run();