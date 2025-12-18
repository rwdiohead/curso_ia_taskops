using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskOps.Tests;

/// <summary>
/// Pruebas de integración para los endpoints de la API de Tareas
/// </summary>
public class TareasApiIntegrationTests : IntegrationTestBase
{
    public TareasApiIntegrationTests(WebApplicationFactory<Program> factory) : base(factory)
    {
    }

    /// <summary>
    /// Test 1: Verifica que el endpoint de health devuelve 200 OK
    /// </summary>
    [Fact]
    public async Task Health_DebeRetornar200OK()
    {
        // Act
        var response = await Client.GetAsync("/api/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var content = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("ok", content.GetProperty("status").GetString());
    }

    /// <summary>
    /// Test 2: Verifica que POST con datos válidos crea una tarea y devuelve 201 Created
    /// </summary>
    [Fact]
    public async Task PostTarea_ConDatosValidos_DebeRetornar201Created()
    {
        // Arrange
        var nuevaTarea = new
        {
            titulo = "Tarea de prueba",
            descripcion = "Esta es una descripción de prueba",
            prioridad = 3,
            estado = "Pendiente"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(nuevaTarea),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await Client.PostAsync("/api/tareas", content);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        // Verificar que tiene Location header
        Assert.NotNull(response.Headers.Location);
        
        // Verificar el contenido de la respuesta
        var tareaCreada = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Tarea de prueba", tareaCreada.GetProperty("titulo").GetString());
        Assert.Equal(3, tareaCreada.GetProperty("prioridad").GetInt32());
        Assert.Equal("Pendiente", tareaCreada.GetProperty("estado").GetString());
        
        // Verificar que se generó un Id
        Assert.NotEqual(Guid.Empty, Guid.Parse(tareaCreada.GetProperty("id").GetString()!));
    }

    /// <summary>
    /// Test 3: Verifica que POST con datos inválidos devuelve 400 Bad Request
    /// </summary>
    [Fact]
    public async Task PostTarea_ConDatosInvalidos_DebeRetornar400BadRequest()
    {
        // Arrange - Titulo muy corto (menos de 3 caracteres) y prioridad inválida
        var tareaInvalida = new
        {
            titulo = "AB", // Título inválido (menos de 3 caracteres)
            descripcion = "Descripción",
            prioridad = 10, // Prioridad inválida (debe ser 1-5)
            estado = "Pendiente"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(tareaInvalida),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await Client.PostAsync("/api/tareas", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        
        // Verificar que contiene errores
        var errorResponse = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(errorResponse.TryGetProperty("errores", out var errores));
        Assert.True(errores.GetArrayLength() > 0);
    }

    /// <summary>
    /// Test 4: Verifica que GET por Id inexistente devuelve 404 Not Found
    /// </summary>
    [Fact]
    public async Task GetTareaPorId_IdInexistente_DebeRetornar404NotFound()
    {
        // Arrange
        var idInexistente = Guid.NewGuid();

        // Act
        var response = await Client.GetAsync($"/api/tareas/{idInexistente}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>
    /// Test 5: Verifica que PUT actualiza correctamente una tarea existente
    /// </summary>
    [Fact]
    public async Task PutTarea_ActualizaTareaExistente_DebeRetornar200OK()
    {
        // Arrange - Primero crear una tarea
        var nuevaTarea = new
        {
            titulo = "Tarea original",
            descripcion = "Descripción original",
            prioridad = 2,
            estado = "Pendiente"
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(nuevaTarea),
            Encoding.UTF8,
            "application/json");

        var createResponse = await Client.PostAsync("/api/tareas", createContent);
        var tareaCreada = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var tareaId = tareaCreada.GetProperty("id").GetString();

        // Preparar actualización
        var tareaActualizada = new
        {
            titulo = "Tarea actualizada",
            descripcion = "Descripción actualizada",
            prioridad = 5,
            estado = "EnProgreso"
        };

        var updateContent = new StringContent(
            JsonSerializer.Serialize(tareaActualizada),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await Client.PutAsync($"/api/tareas/{tareaId}", updateContent);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var tareaRespuesta = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Tarea actualizada", tareaRespuesta.GetProperty("titulo").GetString());
        Assert.Equal("Descripción actualizada", tareaRespuesta.GetProperty("descripcion").GetString());
        Assert.Equal(5, tareaRespuesta.GetProperty("prioridad").GetInt32());
        Assert.Equal("EnProgreso", tareaRespuesta.GetProperty("estado").GetString());
        
        // Verificar que el Id no cambió
        Assert.Equal(tareaId, tareaRespuesta.GetProperty("id").GetString());
    }

    /// <summary>
    /// Test 6: Verifica que DELETE elimina una tarea y el siguiente GET devuelve 404
    /// </summary>
    [Fact]
    public async Task DeleteTarea_EliminaTarea_GetPosteriorDebeRetornar404()
    {
        // Arrange - Primero crear una tarea
        var nuevaTarea = new
        {
            titulo = "Tarea a eliminar",
            descripcion = "Esta tarea será eliminada",
            prioridad = 1,
            estado = "Pendiente"
        };

        var createContent = new StringContent(
            JsonSerializer.Serialize(nuevaTarea),
            Encoding.UTF8,
            "application/json");

        var createResponse = await Client.PostAsync("/api/tareas", createContent);
        var tareaCreada = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var tareaId = tareaCreada.GetProperty("id").GetString();

        // Act - Eliminar la tarea
        var deleteResponse = await Client.DeleteAsync($"/api/tareas/{tareaId}");

        // Assert - Verificar que DELETE devuelve 204 No Content
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        // Act - Intentar obtener la tarea eliminada
        var getResponse = await Client.GetAsync($"/api/tareas/{tareaId}");

        // Assert - Verificar que GET devuelve 404 Not Found
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
