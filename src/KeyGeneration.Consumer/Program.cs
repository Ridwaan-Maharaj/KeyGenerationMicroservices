using KeyGeneration.Consumer.Options;
using KeyGeneration.Consumer.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaOptions>(
    builder.Configuration.GetSection(KafkaOptions.SectionName));

builder.Services.AddHostedService<KeyConsumerWorker>();

var host = builder.Build();
host.Run();
