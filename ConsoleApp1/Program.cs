using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ClaimsTriangle;
using ClaimsTriangle.Application.Options;
using FluentValidation;
using ClaimsTriangle.Application.Validators;
using ClaimsTriangle.Domain.Models;
using ClaimsTriangle.Application.Interfaces;
using ClaimsTriangle.Infrastructure.Registration;
using ClaimsTriangle.Application.Services;


var builder = Host.CreateApplicationBuilder(args);

// add configuration
builder.Configuration.AddJsonFile("appsettings.json",
                                optional: false,
                                reloadOnChange: true);

builder.Services.AddScoped<App>();
builder.Services.AddOptions<FileConfig>()
                .Bind(builder.Configuration.GetSection(nameof(FileConfig)));

builder.Services.AddScoped<IValidator<Claims>, ClaimsValidator>();
builder.Services.AddScoped<IDataProcessor,DataProcessor>();
builder.Services.AddInfrastructure();

var host = builder.Build();

var app = host.Services.GetRequiredService<App>();
await app.RunAsync();


