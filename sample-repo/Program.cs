using Microsoft.EntityFrameworkCore;
using SampleRepo.Infrastructure;
using SampleRepo.Models;
using SampleRepo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("Sample"));
builder.Services.AddHttpClient("smtp", c => c.BaseAddress = new Uri("https://smtp.example.com"));

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ShippingService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddSingleton<CounterService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();
app.MapControllers();
app.Run();
