using Morse.Infrastructure.Data;
using Morse.Sync;

var builder = Host.CreateApplicationBuilder(args);

var provider = builder.Configuration["DatabaseProvider"] ?? "sqlite";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=morse_vessel.db";

builder.Services.AddMorseDatabase(provider, connectionString);
builder.Services.AddHttpClient<Worker>();
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
