using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using MyApp.Api;
using System.Net;
using FluentAssertions;

namespace MyApp.IntegrationTests
{
    public class WordControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public WordControllerIntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = factory.CreateClient();
        }
            // Fichier annulé : anciens tests d'intégration supprimés
            // Note: This file is now empty as all integration tests have been removed.
            // Please refer to the documentation for further details.
            httpResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }
    }
}