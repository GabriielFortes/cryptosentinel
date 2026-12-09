using CryptoSentinel.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

//

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddInfrastructure(connectionString!);

var app = builder.Build();

//
