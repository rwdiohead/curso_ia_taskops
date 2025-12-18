using System.Collections.Concurrent;
using TaskOps.Api.Entities;

namespace TaskOps.Api.Repositories;

/// <summary>
/// Implementación en memoria del repositorio de tareas usando ConcurrentDictionary
/// Sigue el Principio de Responsabilidad Única (SRP) de SOLID
/// </summary>
public class TareaRepository : ITareaRepository
{
    private readonly ConcurrentDictionary<Guid, Tarea> _tareas;

    public TareaRepository()
    {
        _tareas = new ConcurrentDictionary<Guid, Tarea>();
    }

    /// <inheritdoc />
    public Task<Tarea> CrearAsync(Tarea tarea)
    {
        if (!_tareas.TryAdd(tarea.Id, tarea))
        {
            throw new InvalidOperationException($"Ya existe una tarea con el Id {tarea.Id}");
        }

        return Task.FromResult(tarea);
    }

    /// <inheritdoc />
    public Task<Tarea?> ObtenerPorIdAsync(Guid id)
    {
        _tareas.TryGetValue(id, out var tarea);
        return Task.FromResult(tarea);
    }

    /// <inheritdoc />
    public Task<IEnumerable<Tarea>> ListarAsync(string? estado = null, int? prioridad = null)
    {
        var tareas = _tareas.Values.AsEnumerable();

        // Aplicar filtro de estado si se proporciona
        if (!string.IsNullOrWhiteSpace(estado))
        {
            tareas = tareas.Where(t => t.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase));
        }

        // Aplicar filtro de prioridad si se proporciona
        if (prioridad.HasValue)
        {
            tareas = tareas.Where(t => t.Prioridad == prioridad.Value);
        }

        return Task.FromResult(tareas);
    }

    /// <inheritdoc />
    public Task<Tarea?> ActualizarAsync(Guid id, Tarea tarea)
    {
        if (!_tareas.ContainsKey(id))
        {
            return Task.FromResult<Tarea?>(null);
        }

        // Actualizar la tarea manteniendo el mismo Id
        var tareaActualizada = tarea with { Id = id };
        _tareas[id] = tareaActualizada;

        return Task.FromResult<Tarea?>(tareaActualizada);
    }

    /// <inheritdoc />
    public Task<bool> EliminarAsync(Guid id)
    {
        var resultado = _tareas.TryRemove(id, out _);
        return Task.FromResult(resultado);
    }
}
