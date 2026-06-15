using Hangfire;
using Hangfire.LiteDB;
using HangFireTuto.api.Extensions;
using HangFireTuto.api.Features.Email;
using HangFireTuto.api.Features.HangFire;
using HangFireTuto.api.Features.Tests;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//HangFire
builder.Services.AddHangFireService(builder.Configuration);


//services
builder.Services.AddScoped<TestService>();
builder.Services.AddScoped<EmailService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseHangfireDashboard();

app.UseAuthorization();

app.MapControllers();

app.Run();
