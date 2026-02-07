using NUnit.Framework;
using ProductDataApi.Data;
using ProductDataApi.Repository;
using Shouldly;

namespace WebAppUnderTest;

public class ProductService : StartUp
{
    private IProductRepository _productRepository;

    [SetUp]
    public void Setup()
    {
        _productRepository = GetService<IProductRepository>();
    }
    [Test]
    public async Task GetAllProductShouldNotBeNull()
    {
        var product = _productRepository.GetAllProducts();
        Assert.That(product, !Is.Null);
    }

    //[Test]
    //public async Task TestCrud()
    //{
    //    var newProduct = new Product()
    //    {
    //        DateTime = DateTime.Now,
    //        Description = "sdsdsdsdsd",
    //        Name = "Nokia1100",
    //        Price = 1m,
    //        ProductType = ProductType.Nokia
    //    };
    //    var allProduct = _productRepository.GetAllProducts();

    //    allProduct.Count.ShouldBe(5);

    //    _productRepository.CreateProduct(newProduct);

    //    allProduct = _productRepository.GetAllProducts();

    //    allProduct.Count.ShouldBe(6);

    //    var testProduct = allProduct.FirstOrDefault(c => c.Name == newProduct.Name);
    //    var newProductName = "nokia007";
    //    testProduct.Name = newProductName;

    //    _productRepository.UpdateProduct(testProduct);

    //    testProduct = allProduct.FirstOrDefault(c => c.Name == newProductName);
    //    testProduct.ShouldNotBeNull();

    //    _productRepository.DeleteProduct(testProduct.Id);

    //    allProduct = _productRepository.GetAllProducts();
    //    allProduct.Count.ShouldBe(5);





    //}


}
