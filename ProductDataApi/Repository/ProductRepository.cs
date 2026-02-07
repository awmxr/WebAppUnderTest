using ProductDataApi.Data;

namespace ProductDataApi.Repository;

public class ProductRepository : IProductRepository
{
    private readonly ProductDbContext _productDbContext;

    public ProductRepository(ProductDbContext productDbContext)
    {
        _productDbContext = productDbContext;
    }

    public void CreateProduct(Product product)
    {
        if (product != null)
        {
            _productDbContext.Products.Add(product);
            _productDbContext.SaveChanges();
        }
    }

    public void DeleteProduct(int id)
    {
        var product = _productDbContext.Products.FirstOrDefault(x => x.Id == id);
        _productDbContext.Products.Remove(product);
        _productDbContext.SaveChanges();
    }

    public List<Product> GetAllProducts()
    {
        return _productDbContext.Products.ToList();
    }

    public Product GetProductById(int id)
    {
        return _productDbContext.Products.FirstOrDefault(x => x.Id == id);
    }

    public void UpdateProduct(Product product)
    {
        if (product != null)
        {
            _productDbContext.Products.Update(product);
            _productDbContext.SaveChanges();
        }
    }
}
