using MISA.Core.Exceptions;
using MISA.Salary.Fresher.Core.Interfaces.Repository;
using MISA.Salary.Fresher.Infrastructure.Repositories;
using MySqlConnector;
using System.Data;
using MISA.Salary.Fresher.Core.Interfaces.Service; // added
using MISA.Salary.Fresher.Core.Services;
using MISA.Salary.Fresher.Core.Entities;           // added

var builder = WebApplication.CreateBuilder(args);

// Cấu hình Dapper để map tên cột có dấu gạch dưới với tên thuộc tính PascalCase
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

// Lấy chuỗi kết nối từ file cấu hình appsettings.json
var connectionString = builder.Configuration.GetConnectionString("connectionDB");
// Cấu hình CORS để cho phép frontend truy cập API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173") // địa chỉ frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});
// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IDbConnection>(sp => new MySqlConnection(connectionString));

// DI registrations
builder.Services.AddScoped<IPaOrganizationRepository, PaOrganizationRepository>();
builder.Services.AddScoped<IPaOrganizationService, PaOrganizationService>();
builder.Services.AddScoped<IPaSalaryCompositionRepository, PaSalaryCompositionRepository>();
builder.Services.AddScoped<IPaSalaryCompositionService, PaSalaryCompositionService>();
builder.Services.AddScoped<IPaSalaryCompositionSystemRepository, PaSalaryCompositionSystemRepository>();
builder.Services.AddScoped<IPaSalaryCompositionSystemService, PaSalaryCompositionSystemService>();
builder.Services.AddScoped<IPaSalaryOrganizationRepository, PaSalaryOrganizationRepository>();
builder.Services.AddScoped<IPaSalaryOrganizationService, PaSalaryOrganizationService>();
builder.Services.AddScoped<IOrganizationTreeRepository, OrganizationTreeRepository>();
builder.Services.AddScoped<IOrganizationTreeService, OrganizationTreeService>();


var app = builder.Build();

app.UseMiddleware<ValidateExceptionMiddware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
// Enable CORS
app.UseCors("AllowVueApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
