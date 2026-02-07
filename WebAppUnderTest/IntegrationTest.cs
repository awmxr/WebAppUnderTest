

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NUnit.Framework;
using ProductDataApi.Data;
using Shouldly;
using WebAppUnderTest.Helper;

namespace WebAppUnderTest;

public class IntegrationTest : StartUp
{
    public static WebApplicationFactory<Program> _factory;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<ProductDbContext>));
                services.AddDbContext<ProductDbContext>(option =>
                {
                    option.UseInMemoryDatabase("InMemoryProductApi");
                });
            });
        });
    }

    [OneTimeTearDown]
    public void TearDown() => _factory.Dispose();


    [SetUp]
    public void Setup()
    {
        using( var scope = _factory.Services.CreateScope())
        {
            var scopeService = scope.ServiceProvider;
            var dbContext = scopeService.GetRequiredService<ProductDbContext>();
            try
            {
                dbContext.Database.EnsureCreated();
            }
            catch(Exception ex)
            {
                // logger
            }
        }
    }

    [Test]
    public async Task Inegration()
    {
        var webclient = _factory.CreateClient();
        var product = await webclient.GetAsync(Urls.GetAllProduct);
        var result = await product.Content.ReadAsStringAsync();

        result.ShouldNotBeNull();

    }
}
