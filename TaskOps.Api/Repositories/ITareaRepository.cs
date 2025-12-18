using TaskOps.Api.Entities;

namespace TaskOps.Api.Repositories;

/// <summary>
/// Interfaz que define el contrato para el repositorio de tareas
/// Sigue el Principio de Inversión de Dependencias (DIP) de SOLID
/// </summary>
public interface ITareaRepository
{
    /// <summary>
    /// Crea una nueva tarea en el repositorio
    /// </summary>
    /// <param name="tarea">La tarea a crear</param>
    /// <returns>La tarea creada</returns>
    Task<Tarea> CrearAsync(Tarea tarea);

    /// <summary>
    /// Obtiene una tarea por su identificador
    /// </summary>
    /// <param name="id">Identificador de la tarea</param>
    /// <returns>La tarea si existe, null en caso contrario</returns>
    Task<Tarea?> ObtenerPorIdAsync(Guid id);

    /// <summary>
    /// Lista todas las tareas con filtros opcionales
    /// </summary>
    /// <param name="estado">Filtro opcional por estado</param>
    /// <param name="prioridad">Filtro opcional por prioridad</param>
    /// <returns>Lista de tareas que cumplen los filtros</returns>
    Task<IEnumerable<Tarea>> ListarAsync(string? estado = null, int? prioridad = null);

    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    /// <param name="id">Identificador de la tarea a actualizar</param>
    /// <param name="tarea">Los nuevos datos de la tarea</param>
    /// <returns>La tarea actualizada si existe, null en caso contrario</returns>
    Task<Tarea?> ActualizarAsync(Guid id, Tarea tarea);

    /// <summary>
    /// Elimina una tarea del repositorio
    /// </summary>
    /// <param name="id">Identificador de la tarea a eliminar</param>
    /// <returns>true si se eliminó correctamente, false si no existía</returns>
    Task<bool> EliminarAsync(Guid id);
}
