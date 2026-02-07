using Microsoft.AspNetCore.Mvc;
using ProductDataApi.Data;
using ProductDataApi.Repository;

namespace ProductDataApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductApiController : ControllerBase
{
    private readonly IProductRepository _productRepository;

    public ProductApiController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    [HttpGet]
    [Route("/[controller]/[action]")]
    public ActionResult<IList<Product>> Get()
    {
        var list = _productRepository.GetAllProducts();
        return list;
    }

    [HttpGet]
    [Route("/[controller]/[action]/{id}")]
    public ActionResult<Product> GetById(int id)
    {
        return _productRepository.GetProductById(id);
    }


    [HttpPost]
    [Route("/[controller]/[action]")]
    public void Create(Product product)
    {
         _productRepository.CreateProduct(product);
    }

    [HttpPut]
    [Route("/[controller]/[action]")]
    public void Update(Product product)
    {
        _productRepository.UpdateProduct(product);
    }

    [HttpDelete]
    [Route("/[controller]/[action]/{id}")]
    public void Delete(int id)
    {
        _productRepository.DeleteProduct(id);
    }



}
