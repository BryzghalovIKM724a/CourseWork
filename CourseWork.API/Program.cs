using CourseWork.Application.Services;
using CourseWork.Core.Interfaces;
using CourseWork.Infrastructure.Data;
using CourseWork.Infrastructure.Mapping;
using CourseWork.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

builder.Services.AddScoped<IDeviceRepository, DeviceRepository>();
builder.Services.AddScoped<IMeasurementRepository, MeasurementRepository>();

builder.Services.AddScoped<NoiseClassifier>();
builder.Services.AddScoped<DeviceService>();
builder.Services.AddScoped<MeasurementService>();

var clientUrl = builder.Configuration["ClientUrl"];

if (string.IsNullOrEmpty(clientUrl))
{
    throw new InvalidOperationException("Не вказано адресу клієнта.");
}

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(clientUrl)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseCors();

app.MapControllers();

app.Run();