using Microsoft.EntityFrameworkCore;
using MessengerApp.Data;
using MessengerApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=messenger.db"));

builder.Services.AddScoped<MessageService>();

builder.Services.AddScoped<ReportService>();

builder.Services.AddScoped<ModerationService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();