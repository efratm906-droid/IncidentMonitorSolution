
using System.Text.Json.Serialization;
using BL.Services;
using DAL;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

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
