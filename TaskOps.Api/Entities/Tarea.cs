namespace TaskOps.Api.Entities;

/// <summary>
/// Entidad que representa una tarea en el sistema
/// </summary>
public record Tarea
{
    /// <summary>
    /// Identificador único de la tarea
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Título de la tarea
    /// </summary>
    public string Titulo { get; init; } = string.Empty;

    /// <summary>
    /// Descripción opcional de la tarea
    /// </summary>
    public string? Descripcion { get; init; }

    /// <summary>
    /// Prioridad de la tarea (1-5, donde 5 es la más alta)
    /// </summary>
    public int Prioridad { get; init; }

    /// <summary>
    /// Estado actual de la tarea: Pendiente, EnProgreso, Resuelta
    /// </summary>
    public string Estado { get; init; } = "Pendiente";

    /// <summary>
    /// Fecha y hora de creación de la tarea
    /// </summary>
    public DateTime CreadaEn { get; init; }
}
