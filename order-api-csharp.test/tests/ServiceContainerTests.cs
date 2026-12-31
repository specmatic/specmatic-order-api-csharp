using System.Net.Http.Json;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Configurations;
using order_api_csharp.models;
using Xunit;

namespace order_api_csharp.tests
{
    public class ServiceContainerTests
    {
        private const int Port = 8080;

        /// <summary>Runs the service in the .NET runtime image, as it is deployed.</summary>
        [Fact]
        public async Task ListsProducts()
        {
            await using var service = new ContainerBuilder("mcr.microsoft.com/dotnet/aspnet:9.0")
                .WithBindMount(AppContext.BaseDirectory, "/app", AccessMode.ReadOnly)
                .WithWorkingDirectory("/app")
                .WithCommand("dotnet", "order-api-csharp.dll")
                .WithEnvironment("ASPNETCORE_URLS", $"http://+:{Port}")
                .WithPortBinding(Port, true)
                .WithWaitStrategy(Wait.ForUnixContainer()
                    .UntilHttpRequestIsSucceeded(request => request.ForPort(Port).ForPath("/products")))
                .Build();
            await service.StartAsync();

            using var client = new HttpClient();
            var products = await client.GetFromJsonAsync<List<Product>>(
                $"http://{service.Hostname}:{service.GetMappedPublicPort(Port)}/products");

            Assert.Equal(["XYZ Phone", "Gemini"], products!.Select(product => product.Name));
        }
    }
}
