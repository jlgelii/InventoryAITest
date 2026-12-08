using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using Inventory.Api;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Inventory.Test.Configurations.Swagger
{
    public class SwaggerEndpointTests
    {
        [Fact]
        public async Task Swagger_ServesUiAndDocumentWithExistingRoutesAndBearerSecurity()
        {
            using var host = new HostBuilder()
                .ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
                    new Dictionary<string, string> { ["Logging:IsShowException"] = "false" }))
                .ConfigureWebHostDefaults(web => web
                    .UseKestrel()
                    .UseUrls("http://127.0.0.1:0")
                    .UseSetting(WebHostDefaults.ApplicationKey, typeof(Startup).Assembly.FullName)
                    .UseStartup<Startup>())
                .Build();
            await host.StartAsync();

            var addresses = host.Services.GetRequiredService<IServer>()
                .Features.Get<IServerAddressesFeature>().Addresses;
            using var client = new HttpClient { BaseAddress = new System.Uri(Assert.Single(addresses)) };

            var ui = await client.GetStringAsync("/index.html");
            Assert.Contains("/swagger/v1/swagger.json", ui);
            Assert.DoesNotContain("\"queryConfigEnabled\":true", ui);

            using var document = JsonDocument.Parse(await client.GetStringAsync("/swagger/v1/swagger.json"));
            var root = document.RootElement;
            Assert.Equal("3.0.1", root.GetProperty("openapi").GetString());
            Assert.Equal("TekTeachAPIv3", root.GetProperty("info").GetProperty("title").GetString());
            var paths = root.GetProperty("paths");
            Assert.True(paths.GetProperty("/api/Login").TryGetProperty("post", out _));
            Assert.True(paths.GetProperty("/api/User").TryGetProperty("get", out _));
            Assert.True(paths.GetProperty("/api/User").TryGetProperty("post", out _));
            Assert.True(paths.GetProperty("/api/User/{id}").TryGetProperty("put", out _));
            Assert.True(paths.GetProperty("/api/User/{id}").TryGetProperty("delete", out _));
            var bearer = root.GetProperty("components").GetProperty("securitySchemes").GetProperty("Bearer");
            Assert.Equal("apiKey", bearer.GetProperty("type").GetString());
            Assert.Equal("Authorization", bearer.GetProperty("name").GetString());
            Assert.Equal("header", bearer.GetProperty("in").GetString());
            Assert.True(root.GetProperty("security")[0].TryGetProperty("Bearer", out _));
        }
    }
}
