using System.Text;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;
using Serilog;
using Notification.Aplicacao.Abstracoes;
using Notification.Aplicacao.Servicos;
using Notification.Aplicacao.Validacoes;
using Notification.Infraestrutura.Fila;
using Notification.Infraestrutura.Persistencia;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc.ReadFrom.Configuration(ctx.Configuration).WriteTo.Console());

builder.Services.AddControllers().AddJsonOptions(o => o.JsonSerializerOptions.WriteIndented = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var cs = builder.Configuration.GetConnectionString("SqlServer") ?? builder.Configuration["ConnectionStrings:SqlServer"];
builder.Services.AddDbContext<NotificationDbContext>(opt => opt.UseSqlServer(cs));
builder.Services.AddScoped<IRepositorioNotificacoes, RepositorioNotificacoes>();
builder.Services.AddSingleton<RenderizadorTemplateServico>();
builder.Services.AddScoped<NotificacoesServico>();

builder.Services.AddSingleton<IPublicadorFilas>(_ =>
{
    var host = builder.Configuration["RabbitMq:Host"] ?? "rabbitmq";
    var user = builder.Configuration["RabbitMq:Username"] ?? "guest";
    var pass = builder.Configuration["RabbitMq:Password"] ?? "guest";
    return new PublicadorRabbitMq(host, user, pass);
});

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CriarTemplateValidador>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "chave_super_secreta";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "Notification";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "Notification";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddHealthChecks();

builder.Services.AddOpenTelemetry()
    .WithTracing(t => t
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter())
    .WithMetrics(m => m
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter());

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<NotificationDbContext>();
    db.Database.Migrate();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();

app.MapHealthChecks("/health");
app.MapControllers();

app.Run();
