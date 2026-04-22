namespace Cis.Security.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddSwaggerGen();
        builder.Services.AddHealthChecks();

        // Logging with Serilog
        builder.Host.UseSerilog((ctx, cfg) =>
            cfg.WriteTo.Console()
                .WriteTo.PostgreSQL(
                    connectionString: ctx.Configuration.GetConnectionString("DefaultConnection") ?? "Host=localhost;Port=5432;Username=root;Password=P@ssw0rd%;Database=cis_security_db",
                    tableName: "audit_logs",
                    needAutoCreateTable: true
                )
        );

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");

        app.Run();
    }
}
