using WebApiDapper.Data;
using WebApiDapper.Repositories.Implementations;
using WebApiDapper.Repositories.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();


// Registrar factory de conexão
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

// Registrar repositórios
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();


// --- Aplica migrations aqui, antes de startar o servidor ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var connectionFactory = services.GetRequiredService<IDbConnectionFactory>();
        var migrationsFolder = Path.Combine(AppContext.BaseDirectory, "MigrationsFiles"); // ajuste se necessário

        var runner = new SqlMigrationRunner(connectionFactory, migrationsFolder);
        await runner.ApplyMigrationsAsync();

        logger.LogInformation("Migrations aplicadas com sucesso.");
    }
    catch (Exception ex)
    {
        var loggerFactory = scope.ServiceProvider.GetRequiredService<ILoggerFactory>();
        var log = loggerFactory.CreateLogger("MigrationStartup");
        log.LogError(ex, "Erro ao aplicar migrations. Abortando startup.");
        throw; // opcional: encerra o processo para evitar subir com DB inconsistente
    }
}
// ----------------------------------------------------------------

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
