using EShopApp.DAL.SqlServer;
using EShopApp.DAL.SqlServer.DbContexts;
using EShopAppWebApi.Middlewares;
using Microsoft.EntityFrameworkCore;
using EShopApp.Application;
using EShopApp.Repository.Common;
using EShopApp.DAL.SqlServer.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSqlServerDALServices(connectionString);
builder.Services.AddApplicationServices();

builder.Services.AddScoped<IUnitOfWork, SqlUnitOfWork>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlerMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
