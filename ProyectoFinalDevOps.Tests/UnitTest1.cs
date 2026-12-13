using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace ProyectoFinalDevOps.Tests;

public class UnitTest1
{
    [Fact]
    public async Task HomeEndpoint_ReturnsIndexHtml()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);

        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("<!DOCTYPE html>", content);
        Assert.Contains("Proyecto Final DevOps", content);
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsHealthy()
    {
        await using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();

        Assert.Contains("Healthy", content);
    }
}