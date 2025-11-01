using Microsoft.EntityFrameworkCore;
using SSC_subjects.Models;
using SSC_subjects.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ISubject, SubjectRepository>();

builder.Services.AddDbContext<SscdbContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("dbss")));

// Add services to the container.

builder.Services.AddControllers();
// ✅ Add Swagger services
builder.Services.AddEndpointsApiExplorer(); // Required for minimal API and Swagger
builder.Services.AddSwaggerGen();           // Generates Swagger UI

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // ✅ Enable Swagger middleware
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();