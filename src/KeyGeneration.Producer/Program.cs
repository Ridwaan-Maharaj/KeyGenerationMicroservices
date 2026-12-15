using KeyGeneration.Producer.Options;
using KeyGeneration.Producer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<KafkaOptions>(
    builder.Configuration.GetSection(KafkaOptions.SectionName));

builder.Services.AddSingleton<IKeyPublisher, KafkaKeyPublisher>();
builder.Services.AddControllers();

var app = builder.Build();
app.MapControllers();
app.Run();
