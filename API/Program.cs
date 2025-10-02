using API.Controllers;
using Application.Helper.LoggingSystem;
using Application.Interface;
using Application.Mapping;
using Application.Middelware;
using Application.Services;
using InfraStructure.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper;
using Serilog;
using Application.Helper.savefile;

var builder = WebApplication.CreateBuilder(args);

// Set up the connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDBContextcs>(options =>
    options.UseSqlServer(connectionString));

// Register services
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ISaveFile, SaveFile>();
builder.Services.AddScoped(typeof(ILoggingService<>), typeof(LoggingService<>));
builder.Services.AddScoped<IClassService, ClassService>();

// Add services to the container
builder.Services.AddControllers();

// Set up Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure AutoMapper
builder.Services.AddAutoMapper(typeof(MapProfile));

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

var app = builder.Build();

// Register the logging middleware
app.UseMiddleware<LoggingMiddleware>();
// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();