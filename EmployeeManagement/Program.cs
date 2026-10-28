using Application.Common.Behaviors;
using Application.Features.Employees;
using Application.Features.Employees.CreateEmployee;
using Application.Features.Employees.GetEmployee;
using Application.Features.Employees.Mappings;
using Application.Interfaces;
using Application.Services;
using Application.Validators;
using FluentValidation;
using Infrastructure.Contexts;
using Infrastructure.Services;
using MediatR;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Регистрируем сервисы ДО Build()
builder.Services.AddRazorPages();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddValidatorsFromAssemblyContaining<EmployeeValidator>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetEmployees).Assembly));

builder.Services.AddAutoMapper(
    _ => { },
    typeof(EmployeeMappingProfile).Assembly);

builder.Services.AddValidatorsFromAssembly(
    typeof(CreateEmployeeRequestValidator).Assembly);

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));
var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();