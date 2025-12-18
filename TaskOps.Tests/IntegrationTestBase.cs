using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskOps.Tests;

/// <summary>
/// Clase base para pruebas de integración que proporciona la WebApplicationFactory
/// </summary>
public class IntegrationTestBase : IClassFixture<WebApplicationFactory<Program>>
{
    protected readonly HttpClient Client;
    protected readonly WebApplicationFactory<Program> Factory;

    public IntegrationTestBase(WebApplicationFactory<Program> factory)
    {
        Factory = factory;
        
        // Crear cliente HTTP para las pruebas
        Client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }
}
