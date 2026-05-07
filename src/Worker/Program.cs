using Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker.RetailWorker>();

var host = builder.Build();
host.Run();
