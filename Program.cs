using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Configuration - SQLite (más simple y seguro)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=webapp.db"));

// Services Configuration
builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

// ✅ AGREGAR ESTA PARTE QUE TE FALTA:
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Crear la base de datos si no existe
    dbContext.Database.EnsureCreated();

    // ✅ VERIFICAR Y INSERTAR ROLES SI NO EXISTEN
    if (!dbContext.Roles.Any())
    {
        Console.WriteLine("🔧 Insertando roles en la base de datos...");

        dbContext.Roles.Add(new Role { Id = 1, Name = "Admin" });
        dbContext.Roles.Add(new Role { Id = 2, Name = "Editor" });
        dbContext.Roles.Add(new Role { Id = 3, Name = "Lector" });
        dbContext.Roles.Add(new Role { Id = 4, Name = "Usuario" });

        dbContext.SaveChanges();
        Console.WriteLine("✅ Roles insertados exitosamente!");
    }
    else
    {
        var roleCount = dbContext.Roles.Count();
        Console.WriteLine($"✅ Base de datos OK. Hay {roleCount} roles.");
    }
}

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