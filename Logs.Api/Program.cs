using Logs.Entities.DbModel;
using Logs.Repository.Interfaces;
using Logs.Repository.Repositories;
using Logs.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Add Entity Framework
builder.Services.AddDbContext<LogsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add repositories and services
builder.Services.AddScoped<IBrokerMasterRepository, BrokerMasterRepository>();
builder.Services.AddScoped<BrokerMasterService>();

builder.Services.AddScoped<IOverHeadExpenseMasterRepository, OverHeadExpenseMasterRepository>();
builder.Services.AddScoped<IOverHeadExpenseCostRepository, OverHeadExpenseCostRepository>();
builder.Services.AddScoped<OverHeadExpenseService>();

builder.Services.AddScoped<IStandardCostMasterRepository, StandardCostMasterRepository>();
builder.Services.AddScoped<IStandardCostDetailRepository, StandardCostDetailRepository>();
builder.Services.AddScoped<StandardCostService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
