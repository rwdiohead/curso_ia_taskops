namespace TaskOps.Api.DTOs;

/// <summary>
/// DTO para crear una nueva tarea (no incluye Id ni CreadaEn)
/// </summary>
public record CrearTareaDto
{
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
    /// Estado inicial de la tarea: Pendiente, EnProgreso, Resuelta
    /// </summary>
    public string Estado { get; init; } = "Pendiente";
}
