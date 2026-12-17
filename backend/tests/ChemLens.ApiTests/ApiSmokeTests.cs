using System.Net;
using System.Net.Http.Json;
using ChemLens.DAL;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ChemLens.ApiTests;

public sealed class ApiSmokeTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ApiSmokeTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
            {
                var dbDescriptors = services
                    .Where(service =>
                        service.ServiceType == typeof(ChemLensDbContext) ||
                        service.ServiceType == typeof(DbContextOptions<ChemLensDbContext>) ||
                        service.ServiceType.FullName?.Contains("DbContextOptionsConfiguration") == true)
                    .ToList();
                foreach (var descriptor in dbDescriptors)
                    services.Remove(descriptor);
                services.AddDbContext<ChemLensDbContext>(options =>
                    options.UseInMemoryDatabase("api-smoke"));
            });
        });
    }

    [Fact]
    public async Task PublicTopicRouteReturnsEnvelope()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/topics");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("\"success\"");
    }

    [Fact]
    public async Task QuizReadRouteDoesNotExposeAnswerKey()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/quizzes");
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        body.Should().NotContain("correct_answer_json");
        body.Should().NotContain("correctAnswerJson");
        body.Should().NotContain("correctKey");
    }

    [Fact]
    public async Task ProvisioningRequiresAuthentication()
    {
        using var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/provisioning/students",
            new
            {
                username = "student",
                email = "student@example.com",
                password = "Password123!",
                grade = 11
            });

        response.StatusCode.Should().BeOneOf(HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task SwaggerIncludesDocxImportMultipartOperation()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/swagger/v1/swagger.json");
        var document = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        document.Should().Contain("/api/teaching/lessons/import-docx");
        document.Should().Contain("multipart/form-data");
    }
}
