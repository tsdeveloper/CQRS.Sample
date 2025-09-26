using CQRS.Sample.Application.Services.Emails;
using CQRS.Sample.Application.Services.Products;
using CQRS.Sample.Infrastructure.Data;
using CQRS.Sample.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CQRS.Sample.Application.AssemblyReference).Assembly));
builder.Services.AddScoped<IProductCreationValidator, ProductCreationValidator>();
builder.Services.AddScoped<IEmailService, FakeEmailService>();

builder.Services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options =>
    options.UseInMemoryDatabase("CQRSDb")
);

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

app.UseHttpsRedirection();

app.MapControllers();

app.Run();