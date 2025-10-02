using SoftTechChallenge_Back.Data;
using SoftTechChallenge_Back.Middlewares;
using SoftTechChallenge_Back.Models;
using SoftTechChallenge_Back.Repositories;
using SoftTechChallenge_Back.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "SoftTechChallenge API", Version = "v1" });

    // Configura API Key
    c.AddSecurityDefinition("ApiKey", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "Insira a API Key no campo abaixo",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                Scheme = "ApiKeyScheme",
                Name = "ApiKey",
                In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            },
            new List<string>()
        }
    });
});

builder.Services.AddControllers();

// Injeção de dependencias
builder.Services.AddSingleton<DbContext>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ILoggerService, LoggerService>();

// Repositories
builder.Services.AddScoped<IRepository<Usuario>>(sp =>
{
    var db = sp.GetRequiredService<DbContext>();
    return new Repository<Usuario>(db, "usuarios");
});

builder.Services.AddScoped<IRepository<DiarioEmocional>>(sp =>
{
    var db = sp.GetRequiredService<DbContext>();
    return new Repository<DiarioEmocional>(db, "diarios_emocionais");
});

builder.Services.AddScoped<IRepository<Log>>(sp =>
{
    var db = sp.GetRequiredService<DbContext>();
    return new Repository<Log>(db, "log");
});

builder.Services.AddScoped<IRepository<Perguntas>>(sp =>
{
    var db = sp.GetRequiredService<DbContext>();
    return new Repository<Perguntas>(db, "perguntas");
});

builder.Services.AddScoped<IRepository<Avaliacao>>(sp =>
{
    var db = sp.GetRequiredService<DbContext>();
    return new Repository<Avaliacao>(db, "avaliacoes");
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<DbContext>();
    Console.WriteLine("DbContext instanciado.");
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

// Middlewares
app.UseMiddleware<ApiKeyMiddleware>();

app.Run();
