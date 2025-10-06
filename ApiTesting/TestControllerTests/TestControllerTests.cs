using System.Text;
using corr.transact.dbcontext;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
namespace corr.integration.apitest;

public class ApiIntegrationTests: IClassFixture<WebApplicationFactory<corr.integration.api.Program>>
{
    int compNum = 1;
    private readonly WebApplicationFactory<corr.integration.api.Program> _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<corr.integration.api.Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    // [Fact]
    public async Task Create_ItemGroup_success_condition()
    {
        // using (IServiceScope scope = _factory.Services.CreateScope()) {
        //     CorrTransactReadonlyDbContext _context = scope.ServiceProvider.GetRequiredService<CorrTransactReadonlyDbContext>();
        //     var response = await _client.GetAsync("api/test/health");
        //     response.EnsureSuccessStatusCode();
        //     var responseString = await response.Content.ReadAsStringAsync();
        //     Assert.NotNull(responseString);
        //     Assert.Equal("Healthy", responseString);
        // }
    }
}