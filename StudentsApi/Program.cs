using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StudentsApi.Data;
using StudentsApi.DTOs;
using StudentsApi.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssembly(typeof(StudentCreateDTOValidator).Assembly);
builder.Services.AddValidatorsFromAssembly(typeof(StudentPutDTOValidator).Assembly);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(s => {
    s.AddPolicy("Allowfrontend", x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:5173"));
});

builder.Services.AddDbContext<SchoolDbContext>(x => x.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.UseCors("Allowfrontend");

app.Run();
