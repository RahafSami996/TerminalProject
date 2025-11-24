using DailyWriterWorker;

var builder = Host.CreateApplicationBuilder(args);

// ????? Windows Service
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Daily Writer Service";
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();