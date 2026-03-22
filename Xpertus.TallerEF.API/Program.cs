using Microsoft.EntityFrameworkCore;
using Xpertus.TallerEF.API.Data;
using Xpertus.TallerEF.API.Entities;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapPost("/alumnos", async (Alumno entity, AppDbContext db) =>
{
    var result = db.Alumnos.Add(entity);
    await db.SaveChangesAsync();

    return Results.Created("Alumno creado exitosamente", result);
});

app.MapGet("/cursos", async (AppDbContext db) =>
{
    var cursos = await db.Cursos.ToListAsync();
    return Results.Ok(cursos);
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
