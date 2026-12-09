using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.BILL.Extensions;
using UMS.DAL.Data;
using UMS.DAL.Repositories.Implementations;
using UMS.DAL.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IRegistrationRepositories, RegistrationRepositories>();
builder.Services.AddBusinessLogicServices();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
