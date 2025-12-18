using TaskOps.Api.DTOs;
using TaskOps.Api.Entities;
using TaskOps.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registrar el repositorio de tareas como Singleton (una única instancia en memoria)
builder.Services.AddSingleton<ITareaRepository, TareaRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ============================================================================
// ENDPOINTS DE LA API
// ============================================================================

// 1. GET /api/health - Health check endpoint
app.MapGet("/api/health", () =>
{
    return Results.Ok(new { status = "ok" });
})
.WithName("GetHealth")
.WithOpenApi()
.WithTags("Health");

// 2. POST /api/tareas - Crear nueva tarea
app.MapPost("/api/tareas", async (CrearTareaDto dto, ITareaRepository repository) =>
{
    // Validaciones
    var errores = new List<string>();

    // Validar Titulo (3-60 caracteres)
    if (string.IsNullOrWhiteSpace(dto.Titulo))
    {
        errores.Add("El título es requerido.");
    }
    else if (dto.Titulo.Length < 3 || dto.Titulo.Length > 60)
    {
        errores.Add("El título debe tener entre 3 y 60 caracteres.");
    }

    // Validar Prioridad (1-5)
    if (dto.Prioridad < 1 || dto.Prioridad > 5)
    {
        errores.Add("La prioridad debe estar entre 1 y 5.");
    }

    // Validar Estado (solo valores permitidos)
    var estadosValidos = new[] { "Pendiente", "EnProgreso", "Resuelta" };
    if (!estadosValidos.Contains(dto.Estado, StringComparer.OrdinalIgnoreCase))
    {
        errores.Add("El estado debe ser: Pendiente, EnProgreso o Resuelta.");
    }

    // Si hay errores, retornar 400 Bad Request
    if (errores.Any())
    {
        return Results.BadRequest(new { errores });
    }

    // Crear la entidad Tarea
    var tarea = new Tarea
    {
        Id = Guid.NewGuid(),
        Titulo = dto.Titulo,
        Descripcion = dto.Descripcion,
        Prioridad = dto.Prioridad,
        Estado = dto.Estado,
        CreadaEn = DateTime.UtcNow
    };

    // Guardar en el repositorio
    var tareaCreada = await repository.CrearAsync(tarea);

    // Retornar 201 Created con Location header
    return Results.Created($"/api/tareas/{tareaCreada.Id}", tareaCreada);
})
.WithName("CrearTarea")
.WithOpenApi()
.WithTags("Tareas");

// 3. GET /api/tareas/{id} - Obtener tarea por Id
app.MapGet("/api/tareas/{id:guid}", async (Guid id, ITareaRepository repository) =>
{
    var tarea = await repository.ObtenerPorIdAsync(id);

    if (tarea is null)
    {
        return Results.NotFound(new { mensaje = $"No se encontró la tarea con Id {id}" });
    }

    return Results.Ok(tarea);
})
.WithName("ObtenerTareaPorId")
.WithOpenApi()
.WithTags("Tareas");

// 4. GET /api/tareas - Listar tareas con filtros opcionales
app.MapGet("/api/tareas", async (
    string? estado,
    int? prioridad,
    ITareaRepository repository) =>
{
    var tareas = await repository.ListarAsync(estado, prioridad);
    return Results.Ok(tareas);
})
.WithName("ListarTareas")
.WithOpenApi()
.WithTags("Tareas");

// 5. PUT /api/tareas/{id} - Actualizar tarea (solo descripcion, prioridad y estado)
app.MapPut("/api/tareas/{id:guid}", async (Guid id, ActualizarTareaDto dto, ITareaRepository repository) =>
{
    // Verificar que la tarea existe
    var tareaExistente = await repository.ObtenerPorIdAsync(id);
    if (tareaExistente is null)
    {
        return Results.NotFound(new { mensaje = $"No se encontró la tarea con Id {id}" });
    }

    // Validaciones
    var errores = new List<string>();

    // Validar Titulo (3-60 caracteres)
    if (string.IsNullOrWhiteSpace(dto.Titulo))
    {
        errores.Add("El título es requerido.");
    }
    else if (dto.Titulo.Length < 3 || dto.Titulo.Length > 60)
    {
        errores.Add("El título debe tener entre 3 y 60 caracteres.");
    }

    // Validar Prioridad (1-5)
    if (dto.Prioridad < 1 || dto.Prioridad > 5)
    {
        errores.Add("La prioridad debe estar entre 1 y 5.");
    }

    // Validar Estado
    var estadosValidos = new[] { "Pendiente", "EnProgreso", "Resuelta" };
    if (!estadosValidos.Contains(dto.Estado, StringComparer.OrdinalIgnoreCase))
    {
        errores.Add("El estado debe ser: Pendiente, EnProgreso o Resuelta.");
    }

    // Si hay errores, retornar 400 Bad Request
    if (errores.Any())
    {
        return Results.BadRequest(new { errores });
    }

    // Actualizar solo los campos permitidos (mantener Id y CreadaEn originales)
    var tareaActualizada = tareaExistente with
    {
        Titulo = dto.Titulo,
        Descripcion = dto.Descripcion,
        Prioridad = dto.Prioridad,
        Estado = dto.Estado
    };

    await repository.ActualizarAsync(id, tareaActualizada);

    return Results.Ok(tareaActualizada);
})
.WithName("ActualizarTarea")
.WithOpenApi()
.WithTags("Tareas");

// 6. DELETE /api/tareas/{id} - Eliminar tarea
app.MapDelete("/api/tareas/{id:guid}", async (Guid id, ITareaRepository repository) =>
{
    var eliminada = await repository.EliminarAsync(id);

    if (!eliminada)
    {
        return Results.NotFound(new { mensaje = $"No se encontró la tarea con Id {id}" });
    }

    return Results.NoContent();
})
.WithName("EliminarTarea")
.WithOpenApi()
.WithTags("Tareas");

app.Run();

// Hacer Program parcialmente público para tests de integración
public partial class Program { }
