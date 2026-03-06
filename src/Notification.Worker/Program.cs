using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Serilog;
using Notification.Infraestrutura.Persistencia;
using Notification.Worker.Processos;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSerilog((sp, lc) => lc.ReadFrom.Configuration(builder.Configuration).WriteTo.Console());

builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddHttpClientInstrumentation().AddConsoleExporter())
    .WithMetrics(m => m.AddHttpClientInstrumentation().AddConsoleExporter());

var cs = builder.Configuration.GetConnectionString("SqlServer") ?? builder.Configuration["ConnectionStrings:SqlServer"];
builder.Services.AddDbContext<NotificationDbContext>(opt => opt.UseSqlServer(cs));
builder.Services.AddHostedService<ProcessadorNotificacoes>();

var host = builder.Build();

using (var scope = host.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    db.Database.Migrate();
}

host.Run();
