using SchoolAdmission.API.Middleware;
using SchoolAdmission.API.Services;
using SchoolAdmission.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using SchoolAdmission.API.Data;

var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddControllers();
builder.Services.AddScoped<ISchoolClassService, SchoolClassService>();
builder.Services.AddScoped<IAdmissionHoldService, AdmissionHoldService>();
builder.Services.AddHostedService<HoldExpirationService>();
builder.Services.AddOpenApi();

// Configure PostgreSQL database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();



