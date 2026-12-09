using CryptoSentinel.Worker;
using CryptoSentinel.Infrastructure;

var builder = Host.CreateApplicationBuilder(args);

//

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

//builder.Services.AddHostedService<Worker>();
builder.Services.AddInfrastructure(connectionString!);


var host = builder.Build();

host.Run();
